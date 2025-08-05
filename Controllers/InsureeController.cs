using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InsuranceMVC.Models;

namespace InsuranceMVC.Controllers
{
    public class InsureeController : Controller
    {
        private readonly InsuranceContext _context;

        public InsureeController(InsuranceContext context)
        {
            _context = context;
        }

        // GET: Insuree
        public async Task<IActionResult> Index()
        {
            var list = await _context.Insurees.ToListAsync();
            return View(list);
        }

        // GET: Insuree/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var insuree = await _context.Insurees.FirstOrDefaultAsync(m => m.Id == id);
            if (insuree == null) return NotFound();

            return View(insuree);
        }

        // GET: Insuree/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Calculate quote
                insuree.Quote = CalculateQuote(insuree);

                _context.Add(insuree);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(insuree);
        }

        // GET: Insuree/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var insuree = await _context.Insurees.FindAsync(id);
            if (insuree == null) return NotFound();
            return View(insuree);
        }

        // POST: Insuree/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType,Quote")] Insuree insuree)
        {
            if (id != insuree.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Recalculate quote on edit to keep it consistent with rules
                    insuree.Quote = CalculateQuote(insuree);

                    _context.Update(insuree);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InsureeExists(insuree.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(insuree);
        }

        // GET: Insuree/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var insuree = await _context.Insurees.FirstOrDefaultAsync(m => m.Id == id);
            if (insuree == null) return NotFound();

            return View(insuree);
        }

        // POST: Insuree/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var insuree = await _context.Insurees.FindAsync(id);
            if (insuree != null)
            {
                _context.Insurees.Remove(insuree);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Admin View - shows all quotes and basic info
        public async Task<IActionResult> Admin()
        {
            var insurees = await _context.Insurees
                .Select(i => new Insuree
                {
                    Id = i.Id,
                    FirstName = i.FirstName,
                    LastName = i.LastName,
                    EmailAddress = i.EmailAddress,
                    Quote = i.Quote
                }).ToListAsync();

            return View(insurees);
        }

        private bool InsureeExists(int id)
        {
            return _context.Insurees.Any(e => e.Id == id);
        }

        // Centralized quote calculation method (follows assignment rules)
        private decimal CalculateQuote(Insuree insuree)
        {
            decimal monthlyQuote = 50m;

            // Age calculation (safe)
            var today = DateTime.Today;
            int age = today.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth.Date > today.AddYears(-age)) age--;

            // Age-based additions
            if (age <= 18)
            {
                monthlyQuote += 100m;
            }
            else if (age >= 19 && age <= 25)
            {
                monthlyQuote += 50m;
            }
            else // 26 or older
            {
                monthlyQuote += 25m;
            }

            // Car year rules
            if (insuree.CarYear < 2000)
            {
                monthlyQuote += 25m;
            }
            if (insuree.CarYear > 2015)
            {
                monthlyQuote += 25m;
            }

            // Car make/model rules, with null-safe checks
            var make = (insuree.CarMake ?? "").Trim().ToLower();
            var model = (insuree.CarModel ?? "").Trim().ToLower();

            if (make == "porsche")
            {
                monthlyQuote += 25m;

                if (model == "911 carrera")
                {
                    monthlyQuote += 25m; // additional
                }
            }

            // Speeding tickets
            monthlyQuote += (insuree.SpeedingTickets) * 10m;

            // DUI - add 25% (applied on current subtotal)
            if (insuree.DUI)
            {
                monthlyQuote *= 1.25m;
            }

            // Full coverage - add 50%
            var coverage = (insuree.CoverageType ?? "").Trim().ToLower();
            if (coverage.Contains("full") || coverage == "full")
            {
                monthlyQuote *= 1.50m;
            }

            // Round to 2 decimal places
            return Math.Round(monthlyQuote, 2);
        }
    }
}
