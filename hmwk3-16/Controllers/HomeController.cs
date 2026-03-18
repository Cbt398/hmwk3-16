using System.Diagnostics;
using hmwk3_16.Models;
using Microsoft.AspNetCore.Mvc;

namespace hmwk3_16.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=Cars;Integrated Security=true;TrustServerCertificate=true;";

        public IActionResult Index(string sort)
        {
            CarManager mgr = new CarManager(_connectionString);
            var cars = mgr.GetCars();

            if (sort == "asc")
            {
                cars = cars.OrderBy(c => c.Year).ToList();
            }
            else if (sort == "desc")
            {
                cars = cars.OrderByDescending(c => c.Year).ToList();
            }

            CarViewModel vm = new CarViewModel
            {
                Cars = cars,
                Sort = sort
            };

            return View(vm);
        }
        public IActionResult AddCar()
        {
            CarViewModel vm = new CarViewModel
            {
                Car = new Car()
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult AddCar(Car car)
        {
            CarManager mgr = new CarManager(_connectionString);
            mgr.AddCar(car);
            return Redirect("/Home/Index");
        }

    } 
}
