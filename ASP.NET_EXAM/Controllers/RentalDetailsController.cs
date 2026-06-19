using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASP.NET_EXAM.Data;
using ASP.NET_EXAM.Models;
using ASP.NET_EXAM.Models.ViewModels;
 
namespace ASP.NET_EXAM.Controllers
{
    public class RentalDetailsController : Controller
    {
        private readonly AppDbContext _context;

        public RentalDetailsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: RentalDetails
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.RentalDetails.Include(r => r.ComicBook).Include(r => r.Rental);
            return View(await appDbContext.ToListAsync());
        }

        // GET: RentalDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalDetails = await _context.RentalDetails
                .Include(r => r.ComicBook)
                .Include(r => r.Rental)
                .FirstOrDefaultAsync(m => m.RentalDetailId == id);
            if (rentalDetails == null)
            {
                return NotFound();
            }

            return View(rentalDetails);
        }

        // GET: RentalDetails/Create
        public IActionResult Create()
        {
            // show Title as text for the select list (use Title or another display property)
            ViewData["ComicBookId"] = new SelectList(_context.ComicBooks, "ComicBookID", "Title");
            // AppDbContext currently has property named Retails (typo). If you rename it to Rentals, update this.
            ViewData["RentalId"] = new SelectList(_context.Retails, "RentalID", "RentalID");
            return View();
        }

        // POST: RentalDetails/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RentalDetailId,RentalId,ComicBookId,Quantity,PricePerDay")] RentalDetails rentalDetails)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rentalDetails);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComicBookId"] = new SelectList(_context.ComicBooks, "ComicBookID", "Title", rentalDetails.ComicBookId);
            ViewData["RentalId"] = new SelectList(_context.Retails, "RentalID", "RentalID", rentalDetails.RentalId);
            return View(rentalDetails);
        }

        // GET: RentalDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalDetails = await _context.RentalDetails.FindAsync(id);
            if (rentalDetails == null)
            {
                return NotFound();
            }
            ViewData["ComicBookId"] = new SelectList(_context.ComicBooks, "ComicBookID", "Title", rentalDetails.ComicBookId);
            ViewData["RentalId"] = new SelectList(_context.Retails, "RentalID", "RentalID", rentalDetails.RentalId);
            return View(rentalDetails);
        }

        // POST: RentalDetails/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RentalDetailId,RentalId,ComicBookId,Quantity,PricePerDay")] RentalDetails rentalDetails)
        {
            if (id != rentalDetails.RentalDetailId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rentalDetails);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RentalDetailsExists(rentalDetails.RentalDetailId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComicBookId"] = new SelectList(_context.ComicBooks, "ComicBookID", "Title", rentalDetails.ComicBookId);
            ViewData["RentalId"] = new SelectList(_context.Retails, "RentalID", "RentalID", rentalDetails.RentalId);
            return View(rentalDetails);
        }

        // GET: RentalDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalDetails = await _context.RentalDetails
                .Include(r => r.ComicBook)
                .Include(r => r.Rental)
                .FirstOrDefaultAsync(m => m.RentalDetailId == id);
            if (rentalDetails == null)
            {
                return NotFound();
            }

            return View(rentalDetails);
        }

        // POST: RentalDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rentalDetails = await _context.RentalDetails.FindAsync(id);
            if (rentalDetails != null)
            {
                _context.RentalDetails.Remove(rentalDetails);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RentalDetailsExists(int id)
        {
            return _context.RentalDetails.Any(e => e.RentalDetailId == id);
        }

        // GET: /RentalDetails/Report
        // Example: /RentalDetails/Report?startDate=2024-10-01&endDate=2024-10-20
        public async Task<IActionResult> Report(DateTime? startDate, DateTime? endDate)
        {
            var vm = new RentalReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate
            };

            if (startDate.HasValue && endDate.HasValue)
            {
                var s = startDate.Value.Date;
                var e = endDate.Value.Date;

                var query = _context.RentalDetails
                    .Include(rd => rd.Rental)
                        .ThenInclude(r => r.Customer)
                    .Include(rd => rd.ComicBook)
                    // ensure Rental is not null and filter by RentalDate (date portion only)
                    .Where(rd => rd.Rental != null &&
                                 rd.Rental.RentalDate.Date >= s &&
                                 rd.Rental.RentalDate.Date <= e)
                    .OrderBy(rd => rd.Rental!.RentalDate)
                    .ThenBy(rd => rd.RentalDetailId)
                    .Select(rd => new RentalReportRow
                    {
                        BookName = rd.ComicBook != null ? rd.ComicBook.Title : string.Empty,
                        RentalDate = rd.Rental!.RentalDate,
                        ReturnDate = rd.Rental.ReturnDate,
                        CustomerName = rd.Rental.Customer != null ? rd.Rental.Customer.FullName : string.Empty,
                        Quantity = rd.Quantity
                    });

                var list = await query.ToListAsync();

                for (int i = 0; i < list.Count; i++)
                    list[i].No = i + 1;

                vm.Rows = list;
            }

            return View(vm);
        }
    }
}