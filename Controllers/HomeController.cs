using FlightApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FlightApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FlightContext _context;

        public HomeController(FlightContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var flights = _context.Flights
                .OrderBy(f => f.DepartureDate)
                .ToList();

            return View(flights);
        }

        public IActionResult Privacy() => View();
    }
}