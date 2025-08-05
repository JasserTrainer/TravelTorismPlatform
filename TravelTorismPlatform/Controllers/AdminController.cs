using TravelTorismPlatform.Context;
using TravelTorismPlatform.DTOs;
using TravelTorismPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;

namespace TravelTorismPlatform.Controllers
{
    public class AdminController : Controller
    {
        private readonly TorismTripDbContext dbContext;
        private readonly IWebHostEnvironment _env;
        public AdminController(TorismTripDbContext _dbContext, IWebHostEnvironment env)
        {
            dbContext = _dbContext;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardCounterDTO();
            dashboard.UserCount = await dbContext.Users.Where(x => x.IsDeleted == false
            && x.UserType == "Customer").CountAsync();
            dashboard.TripCount = await dbContext.Trips.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.OrderCompleted = await dbContext.Orders.Where(x => x.IsDeleted == false
            && x.IsComplete == true).CountAsync();
            dashboard.EmployeeCount = await dbContext.Users.Where(x => x.IsDeleted == false
            && x.UserType == "Employee").CountAsync();
            dashboard.ProvidedTripCount = await dbContext.OrderTripEmployees.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.CategoriesCount = await dbContext.Categories.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.Testimonails = await dbContext.Testimoials.CountAsync();

            ViewBag.Visits = dbContext.Visits.Count();
            return View(dashboard);
        }
        public async Task<IActionResult> Users()
        {
            //Get All Teams
            var customers = await (from user in dbContext.Users
                                   where user.UserType == "Customer" && user.IsDeleted == false
                                   orderby user.CreationDate ascending
                                   select new SystemUserDTO
                                   {
                                       Id = user.Id,
                                       Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : user.Image,
                                       Name = user.FirstName + " " + user.LastName,
                                       Email = user.Email,
                                       JoinDate = user.CreationDate.ToShortDateString(),
                                       Nationality = user.Nationality,
                                       Phone = user.CountryCode + "-" + user.Phone
                                   }).ToListAsync();
            return View(customers);
        }
        public async Task<IActionResult> Categories()
        {
            var categories = await (from category in dbContext.Categories
                                    select category)
                                    .ToListAsync();
            categories.ForEach(x => x.Image = "" + x.Image);
           
            return View(categories);
        }
        public async Task<IActionResult> CreateCategory()
        {
            return View();
        }
        public async Task<IActionResult> UpdateCategory(int Id)
        {
            var query = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {

                return View(query);
            }
            return RedirectToAction("Categories");

        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, string desc, IFormFile image)
        {
            Category category = new Category()
            {
                CreationDate = DateTime.Now,
                UpdateDate = null,
                IsDeleted = false,
                Description = desc,
                Name = name,
                Image = image == null ? "" : await UploadImageAndGetURL(image)
            };
            await dbContext.AddAsync(category);
            await dbContext.SaveChangesAsync();
            return RedirectToAction("Categories");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(int categoryId, string name, string desc, IFormFile image)
        {
            var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == categoryId);
            if (category != null)
            {
                category.Description = desc;
                category.Name = name;
                category.Image = image == null ? "" : await UploadImageAndGetURL(image);
                category.UpdateDate = DateTime.Now;
                dbContext.Update(category);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Categories");

        }
        public async Task<IActionResult> Trips()
        {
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
                                      Image = Trip.Image,
                                      Price = Trip.Price,
                                      Unit = Trip.Unit,
                                      Time = $"Since {Trip.CreationDate.ToShortTimeString()}"
                                  }).ToListAsync();

            return View(Trips);
        }
        public async Task<IActionResult> CreateTrip()
        {
            return View(await dbContext.Categories.Where(x=>x.IsDeleted ==  false).ToListAsync());
        }
        public async Task<IActionResult> UpdateTrip(int Id)
        {
            var query = await dbContext.Trips.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {

                return View(Tuple.Create<Trip, List<Category>>(query, await dbContext.Categories.ToListAsync()));
            }
            return RedirectToAction("Trips");

        }
        [HttpPost]
        public async Task<IActionResult> CreateTrip(int categoryId, string desc, string name,
            float price, string unit, IFormFile image)
        {
            Trip Trip = new Trip()
            {
                CategoryId = categoryId,
                CreationDate = DateTime.Now,
                UpdateDate = null,
                IsDeleted = false,
                Description = desc,
                Name = name,
                Price = price,
                Unit = unit,
                Image = image == null ? "" : await UploadImageAndGetURL(image)
            };
            await dbContext.AddAsync(Trip);
            await dbContext.SaveChangesAsync();
            return RedirectToAction("Trips");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTrip(int TripId, int categoryId, string desc, string name,
            float price, string unit, IFormFile image)
        {
            var Trip = await dbContext.Trips.FirstOrDefaultAsync(x => x.Id == TripId);
            if (Trip != null)
            {
                Trip.CategoryId = categoryId;
                Trip.CreationDate = DateTime.Now;
                Trip.UpdateDate = null;
                Trip.IsDeleted = false;
                Trip.Description = desc;
                Trip.Name = name;
                Trip.Price = price;
                Trip.Unit = unit;
                Trip.Image = image == null ? "" : await UploadImageAndGetURL(image);
                dbContext.Update(Trip);
                await dbContext.SaveChangesAsync();

            }
            return RedirectToAction("Trips");
        }

        public async Task<IActionResult> Testimonials()
        {
            //Testimonials
            var testimoials = await (from user in dbContext.Users
                                     join comment in dbContext.Testimoials
                                     on user.Id equals comment.CustomerId
                                     where user.IsDeleted == false && user.UserType == "Customer"
                                     && comment.IsDeleted == true
                                     orderby comment.CreationDate descending
                                     select new UserTestimonailDTO
                                     {
                                         Id = comment.Id,
                                         Comment = comment.Comment,
                                         Title = comment.Title,
                                         Date = comment.CreationDate.ToShortDateString(),
                                         IsDeleted = comment.IsDeleted,
                                         UserEmail = user.Email,
                                         UserName = user.FirstName + " " + user.LastName

                                     }).ToListAsync();
            return View(testimoials);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTestimonail(int Id, bool isApproved)
        {
            var query = await dbContext.Testimoials.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {
                query.IsDeleted = !isApproved;
                dbContext.Update(query);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Testimonials");
        }
        public async Task<IActionResult> Orders()
        {
            var query = new List<OrderDTO>();
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                query = await (from order in dbContext.Orders
                               where order.IsCheckedOut == true && order.IsPaid == true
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
                                   Status = order.IsApproved == true ? "Approved" : order.IsApproved == false ? "Rejected" : "Pending",
                                   IsApproved = order.IsApproved,
                               }).ToListAsync();
            }
            return View(query);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateOrder(int Id, bool isApproved)
        {
            var query = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {
                query.IsApproved = isApproved;
                dbContext.Update(query);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }
        public async Task<IActionResult> OrderTripDetails(int Id)
        {
            var query = await (from item in dbContext.OrderTripEmployees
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
                                   EmployeeName = "",
                                   LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                                   : ((DateTime)item.UpdateDate).ToShortDateString()
                               }).ToListAsync();

            return View("OrderTripDetails", query);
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
        public async Task<string> UploadImageAndGetURL(IFormFile file)
        {
            string uploadFolder = Path.Combine(_env.WebRootPath, "Uploads");
            if (file == null || file.Length == 0)
            {
                throw new Exception("Please Enter Valid File");
            }
            string newFileURL = DateTime.Now.ToString() + "" + file.FileName;
            string newFileURL2 = Guid.NewGuid().ToString() + "" + file.FileName;
            using (var inputFile = new FileStream(Path.Combine(uploadFolder, newFileURL2), FileMode.Create))
            {
                await file.CopyToAsync(inputFile);
            }
            return newFileURL2;
        }
    }
}
