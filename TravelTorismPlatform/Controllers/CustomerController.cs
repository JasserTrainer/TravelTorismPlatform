using TravelTorismPlatform.Context;
using TravelTorismPlatform.DTOs;
using TravelTorismPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TravelTorismPlatform.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TorismTripDbContext dbContext;

        public CustomerController(TorismTripDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> AboutUs()
        {
            //Get All Teams
           
            return View();
        }
        public async Task<IActionResult> Trips()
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
                                   Category = category.Name,
                                   Image = Trip.Image == null ? "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSVWpatZWbs8j6rGvah49EWHr8m6vmywvjUgw&s" : Trip.Image,
                                   Price = Trip.Price,
                                   Unit = Trip.Unit,
                                   Time = $"Since {Trip.CreationDate.ToShortTimeString()}"
                               }).ToListAsync();
            var categories = await dbContext.Categories.ToListAsync();
            return View(Tuple.Create(Trips, categories));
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
        public async Task<IActionResult> RequestTrip(int Id)
        {
            //Trip Details With Order Filling Infos
            var query = await (from Trip in dbContext.Trips
                               join category in dbContext.Categories
                               on Trip.CategoryId equals category.Id
                               where Trip.IsDeleted == false
                               && Trip.Id == Id
                               orderby Trip.CreationDate ascending
                               select new TripDTO
                               {
                                   Id = Trip.Id,
                                   Name = Trip.Name,
                                   Description = Trip.Description,
                                   Category = category.Name,
                                   Image = Trip.Image == null ? "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSVWpatZWbs8j6rGvah49EWHr8m6vmywvjUgw&s" : Trip.Image,
                                   Price = Trip.Price,
                                   Unit = Trip.Unit,
                                   Time = $"Since {Trip.CreationDate.ToShortTimeString()}"
                               }).FirstOrDefaultAsync();
            return View(query);
        }
        [HttpPost]
        public async Task<IActionResult> RegisterTrip(int TripId, int unit)
        {
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {
                var Trip = await dbContext.Trips.FirstOrDefaultAsync(x => x.Id == TripId);
                var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
                if (order != null && Trip != null)
                {
                    order.TotalPrice += Trip.Price * unit;
                    order.UpdateDate = DateTime.Now;
                    dbContext.Update(order);
                    await dbContext.SaveChangesAsync();
                    OrderTrip orderTrip = new OrderTrip()
                    {
                        IsDeleted = false,
                        Note = "",
                        CreationDate = DateTime.Now,
                        UpdateDate = null,
                        TripId = TripId,
                        OrderId = (int)orderId,
                        Units = unit
                    };
                    await dbContext.OrderTripEmployees.AddAsync(orderTrip);
                    await dbContext.SaveChangesAsync();
                    if (orderTrip.Id > 0)
                    {
                        return RedirectToAction("CheckoutOrder", "Customer");
                    }
                    ViewBag.ErrorTitle = "Failed To Store The Selected Trips";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    return RedirectToAction("Error");
                }
                else
                {
                    ViewBag.ErrorTitle = "Failed To Store The Selected Trips";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    return RedirectToAction("Error");
                }
            }
            else
            {
                ViewBag.ErrorTitle = "No Any Order Was Available";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }
        }
        public async Task<IActionResult> CheckoutOrder()
        {
            var query = new List<SelectedTripDTO>();
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {
                query = await (from item in dbContext.OrderTripEmployees
                               join Trip in dbContext.Trips on item.TripId equals Trip.Id
                               where item.IsDeleted == false && item.OrderId == orderId
                               orderby item.UpdateDate descending
                               select new SelectedTripDTO
                               {
                                   Id = item.Id,
                                   TripName = Trip.Name,
                                   Note = item.Note,
                                   Unit = item.Units.ToString(),
                                   Price = item.Units * Trip.Price,
                                   EmployeeName = "No Assigned Yet",
                                   LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                                   : ((DateTime)item.UpdateDate).ToShortDateString()
                               }).ToListAsync();
            }
            return View(query);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveTrip(int Id)
        {
            var Trip = await dbContext.OrderTripEmployees.FirstOrDefaultAsync(x => x.Id == Id);
            if (Trip != null)
            {
                dbContext.OrderTripEmployees.Remove(Trip);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("CheckoutOrder", "Customer");
            }
            else
            {
                ViewBag.ErrorTitle = "No Any Trip To Remove";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CheckoutOrder(string address
            , string city, string region, DateTime Tripdate, string visa, string code)
        {
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {
                var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
                if (order != null)
                {
                    var paymentMethod = await dbContext.PaymentMethods.FirstOrDefaultAsync
                        (x => x.VisaNumber == visa && x.IsDeleted == false
                        && x.Balance >= order.TotalPrice && x.Code == code);
                    if (paymentMethod != null)
                    {
                        order.Title = "Trip Request";
                        order.Note = "";
                        order.Address = address;
                        order.City = city;
                        order.Region = region;
                        order.TripDate = Tripdate;
                        order.UpdateDate = DateTime.Now;
                        order.CompletDate = null;
                        order.IsPaid = true;
                        order.IsApproved = false;
                        order.IsCheckedOut = true;
                        dbContext.Update(order);
                        await dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        ViewBag.ErrorTitle = "Failed To Pay";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        return RedirectToAction("Error");
                    }


                }
                var Id = HttpContext.Session.GetInt32("Id");
                if (Id != null)
                {


                    Models.Order neworder = new Models.Order()
                    {
                        CustomerId = (int)Id,
                        IsApproved = null,
                        Address = "",
                        City = "",
                        Region = "",
                        CompletDate = null,
                        CreationDate = DateTime.Now,
                        IsComplete = false,
                        IsDeleted = false,
                        IsPaid = false,
                        Note = "",
                        PaymentMethodId = null,
                        TripDate = null,
                        Title = $"New Order For ",
                        TotalPrice = 0,
                        UpdateDate = null,
                        IsCheckedOut = false,
                    };
                    await dbContext.Orders.AddAsync(neworder);
                    await dbContext.SaveChangesAsync();
                    if (neworder.Id > 0)
                        HttpContext.Session.SetInt32("OrderId", neworder.Id);
                    else
                    {
                        ViewBag.ErrorTitle = "Failed To Create Order";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        return RedirectToAction("Error");

                    }
                }
                return RedirectToAction("MyOrderHistory");
            }
            else
            {
                ViewBag.ErrorTitle = "Failed To Checkout Order";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }

        }
        public async Task<IActionResult> MyOrderHistory()
        {
            var query = new List<OrderDTO>();
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                ViewBag.IsThereComment = await dbContext.Testimoials.AnyAsync(
                    x=>x.IsDeleted == false && x.CustomerId == Id);
                query = await (from order in dbContext.Orders
                               where order.IsCheckedOut == true && order.IsPaid == true
                               && order.CustomerId == Id
                               orderby order.TripDate descending
                               select new OrderDTO
                               {
                                   Id = order.Id,
                                   Title = order.Title,
                                   Description = order.Note,
                                   CreatedDate = order.CreationDate.ToShortDateString(),
                                   CompletedDate = order.CompletDate == null ? "Not Completed Yet" : ((DateTime)order.CompletDate).ToShortDateString(),
                                   TripDate = order.TripDate == null ? ((DateTime)order.TripDate).ToShortDateString() : "Failed To Get",
                                   TotalPrice = order.TotalPrice == null ? 0 : (float)order.TotalPrice,
                                   Status = order.IsComplete == true ? "Completed" : "Pending"
                               }).ToListAsync();
            }
            return View(query);
        }

        public async Task<IActionResult> MyOrderDetails(int Id)
        {
           var  query = await (from item in dbContext.OrderTripEmployees
                           join Trip in dbContext.Trips on item.TripId equals Trip.Id
                           where item.IsDeleted == false && item.OrderId == Id
                               orderby item.UpdateDate descending
                           select new SelectedTripDTO
                           {
                               Id = item.Id,
                               TripName = Trip.Name,
                               Note = item.Note,
                               Unit = item.Units.ToString(),
                               Price = item.Units * Trip.Price,
                               EmployeeName = "No Assigned Yet",
                               LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                               : ((DateTime)item.UpdateDate).ToShortDateString()
                           }).ToListAsync();
            return View(query);
        }
        [HttpPost]
        public async Task<IActionResult> CreateComment(string note)
        {
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                Testimoial comment = new Testimoial()
                {
                    Comment = note,
                    Title = "Comment",
                    CreationDate = DateTime.Now,
                    CustomerId = (int)Id,
                    IsDeleted = true,
                    UpdateDate = null
                };
                await dbContext.Testimoials.AddAsync(comment);
                await dbContext.SaveChangesAsync();
                if (comment.Id > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorTitle = "Failed To Store The Selected Trips";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    return RedirectToAction("Error");
                }
            }
            else
            {
                ViewBag.ErrorTitle = "Failed To Store The Selected Trips";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }
        }
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("Id");
            HttpContext.Session.Remove("OrderId");
            HttpContext.Session.Remove("Type");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Error()
        {
            ViewBag.ErrorTitle = "";
            ViewBag.Time = DateTime.Now.ToShortDateString();
            return View();
        }

    }
}
