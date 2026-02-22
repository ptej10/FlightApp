using System.Linq;
using FlightApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlightApp.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext _context;

        public FlightController(FlightContext context)
        {
            _context = context;
        }

        // LIST PAGE
        public IActionResult Index()
        {
            var flights = _context.Flights
                .OrderBy(f => f.DepartureDate)
                .ToList();

            return View(flights);
        }

        // ADD (GET) - reuse Edit view
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("Edit", new FlightInfo());
        }

        // EDIT (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";

            var flight = _context.Flights.Find(id);
            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }

        // ADD/EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FlightInfo flight)
        {
            if (ModelState.IsValid)
            {
                if (flight.Id == 0)
                    _context.Flights.Add(flight);      // Add
                else
                    _context.Flights.Update(flight);   // Edit

                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ViewBag.Action = (flight.Id == 0) ? "Add" : "Edit";
                return View(flight);
            }
        }

        // DELETE CONFIRM (GET)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var flight = _context.Flights.Find(id);
            if (flight == null)
            {
                return NotFound();
            }
            return View(flight);
        }

        // DELETE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(FlightInfo flight)
        {
            _context.Flights.Remove(flight);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}