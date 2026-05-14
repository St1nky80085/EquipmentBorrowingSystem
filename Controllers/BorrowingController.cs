using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquipmentBorrowingSystem.Data;
using EquipmentBorrowingSystem.Models;

namespace EquipmentBorrowingSystem.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly AppDbContext _context;

        public BorrowingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Borrowing/Index
        public async Task<IActionResult> Index(string searchString, string statusFilter)
        {
            var records = _context.BorrowRecords.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                records = records.Where(r =>
                    r.EquipmentName.Contains(searchString) ||
                    r.BorrowerName.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                records = records.Where(r => r.Status == statusFilter);
            }

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter;

            return View(await records.ToListAsync());
        }

        // GET: Borrowing/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.BorrowRecords.FirstOrDefaultAsync(r => r.BorrowId == id);
            if (record == null) return NotFound();

            return View(record);
        }

        // GET: Borrowing/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Borrowing/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EquipmentName,BorrowerName,BorrowDate,DueDate,Status,Remarks")] BorrowRecord record)
        {
            if (ModelState.IsValid)
            {
                _context.Add(record);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Borrow record added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(record);
        }

        // GET: Borrowing/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.BorrowRecords.FindAsync(id);
            if (record == null) return NotFound();

            return View(record);
        }

        // POST: Borrowing/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BorrowId,EquipmentName,BorrowerName,BorrowDate,DueDate,Status,Remarks")] BorrowRecord record)
        {
            if (id != record.BorrowId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(record);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Borrow record updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.BorrowRecords.Any(r => r.BorrowId == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(record);
        }

        // GET: Borrowing/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.BorrowRecords.FirstOrDefaultAsync(r => r.BorrowId == id);
            if (record == null) return NotFound();

            return View(record);
        }

        // POST: Borrowing/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);
            if (record != null)
            {
                _context.BorrowRecords.Remove(record);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Borrow record deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
