using TravelTorismPlatform.Context;
using TravelTorismPlatform.DTOs;
using TravelTorismPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using System.Diagnostics;

namespace TravelTorismPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly TorismTripDbContext dbContext;

        public HomeController(TorismTripDbContext _dbContext)
        {
            dbContext = _dbContext;
            Visits visits   = new Visits()
            {
                CreationDate = DateTime.Now,
                IsDeleted = false,
                UserIPAddress = "127.0.0.1"
            };
            dbContext.Add(visits);
            dbContext.SaveChanges();
        }

        public  async Task<IActionResult> Index()
        {
            
            return View();
        }
        public  async Task<IActionResult> AboutUs()
        {
            return View();
        }
        public  async Task<IActionResult> Trips()
        {
            //Trips In Site With Button To Access Login 
            var Trips = await (from Trip in dbContext.Trips
                                  join category in dbContext.Categories
                                  on Trip.CategoryId equals category.Id
                                  where Trip.IsDeleted == false  
                                  orderby Trip.CreationDate ascending
                                  select new TripDTO
                                  {
                                      Id = Trip.Id,
                                      Name = Trip.Name,
                                      Description = Trip.Description,
                                      Category =category.Name,
                                      Image = Trip.Image == null? "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSVWpatZWbs8j6rGvah49EWHr8m6vmywvjUgw&s" : Trip.Image,
                                      Price = Trip.Price,    
                                      Unit = Trip.Unit,
                                      Time = $"Since {Trip.CreationDate.ToShortTimeString()}"
                                  }).ToListAsync();
            var categories = await dbContext.Categories.ToListAsync();
            return View(Tuple.Create(Trips,categories));
        }
        [HttpPost]
        public async Task<IActionResult> SearchTrips(int categoryID, int priceRange)
        {
            var Trips = await (from Trip in dbContext.Trips
                               join category in dbContext.Categories
                               on Trip.CategoryId equals category.Id
                               where Trip.IsDeleted == false
                               && Trip.CategoryId == categoryID 
                               && Trip.Price >= priceRange
                               orderby Trip.CreationDate ascending
                               select new TripDTO
                               {
                                   Id = Trip.Id,
                                   Name = Trip.Name,
                                   Description = Trip.Description,
                                   Category = category.Name,
                                   Image = Trip.Image == null ?"https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSVWpatZWbs8j6rGvah49EWHr8m6vmywvjUgw&s" : Trip.Image,
                                   Price = Trip.Price,
                                   Unit = Trip.Unit,
                                   Time = $"Since {Trip.CreationDate.ToShortTimeString()}"
                               }).ToListAsync();
            var categories = await dbContext.Categories.ToListAsync();
            return View("Trips", Tuple.Create(Trips, categories));
        }
        public async Task<IActionResult> Error()
        {
            ViewBag.ErrorTitle = "";
            ViewBag.Time = DateTime.Now.ToShortDateString();
            return View();
        }
        public  async Task<IActionResult> Login()
        {
            return View();
        }
        public  async Task<IActionResult> Register()
        {
            return View();
        }
        [HttpPost]
        public  async Task<IActionResult> Login(string email,string password)
        {
            var user  = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email
            && x.Password == password && x.IsDeleted == false);
            if (user == null)
            {
                
                var query = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
                if (query != null)
                {
                    if(query.IsDeleted)
                        ViewBag.ErrorTitle = "Your Account Has Been Suspend";
                    else
                        ViewBag.ErrorTitle = "Wrong User Name Or Password";
                }
                else
                {
                    ViewBag.ErrorTitle = "User Not Found";
                }
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return View("Error");
            }
            else
            {
                HttpContext.Session.SetInt32("Id", user.Id);
                HttpContext.Session.SetString("Type",user.UserType);
                var query = await dbContext.Orders.FirstOrDefaultAsync(x => x.CustomerId == user.Id
                && x.IsDeleted == false && x.IsComplete == false && x.IsCheckedOut == false);
                if(query != null)
                {
                    HttpContext.Session.SetInt32("OrderId", query.Id);
                }
                else
                {
                    Models.Order order = new Models.Order()
                    {
                        CustomerId = user.Id,
                        IsApproved = null,
                        Address = "",
                        City = "",
                        Region = "",
                        CompletDate = null,
                        CreationDate =DateTime.Now, 
                        IsComplete = false,
                        IsDeleted = false,
                        IsPaid = false,
                        Note = "",
                        PaymentMethodId = null,
                        TripDate = null,
                        Title = $"New Order For {user.FirstName } - {user.LastName}",
                        TotalPrice = 0,
                        UpdateDate = null,
                        IsCheckedOut = false,
                    };
                    await dbContext.Orders.AddAsync(order);
                    await dbContext.SaveChangesAsync();
                    if (order.Id > 0)
                        HttpContext.Session.SetInt32("OrderId", order.Id);
                    else
                    {
                        ViewBag.ErrorTitle = "Failed To Create Order";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        return RedirectToAction("Error");

                    }
                }
                if (user.UserType == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Customer");
                }

            }
        }
        [HttpPost]
        public  async Task<IActionResult> Register(string firstname , string lastname,
            string email,string password,string nationality,string phone,string countrycode)
        {
            User cutomer = new User()
            {
                FirstName = firstname,
                LastName = lastname,
                Email = email,
                Password = password,
                Nationality = nationality,
                CountryCode = countrycode,
                CreationDate = DateTime.Now,
                UpdateDate = null,
                Image = null,
                Phone = phone,
                UserType= "Customer", 
                IsDeleted = false,
            };
            await dbContext.Users.AddAsync(cutomer);
            await dbContext.SaveChangesAsync();
            if (cutomer.Id > 0)
            return RedirectToAction("Login", "Home");
            else
            {
                ViewBag.ErrorTitle = "Failed To Register New Customer";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }
        }
    }
}
