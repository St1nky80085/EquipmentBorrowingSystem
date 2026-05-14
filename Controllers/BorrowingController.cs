using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        // Helper: populate dropdowns for Equipment and Borrower
        private void PopulateDropdowns(object? selectedEquipment = null, object? selectedBorrower = null)
        {
            ViewBag.EquipmentList = new SelectList(_context.Equipments.OrderBy(e => e.EquipmentName),
                                                   "EquipmentId", "EquipmentName", selectedEquipment);
            ViewBag.BorrowerList  = new SelectList(_context.Borrowers.OrderBy(b => b.BorrowerName),
                                                   "BorrowerId",  "BorrowerName",  selectedBorrower);
        }

        // GET: Borrowing/Index
        public async Task<IActionResult> Index(string searchString, string statusFilter)
        {
            var records = _context.BorrowRecords
                .Include(r => r.Equipment)
                .Include(r => r.Borrower)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                records = records.Where(r =>
                    r.Equipment!.EquipmentName.Contains(searchString) ||
                    r.Borrower!.BorrowerName.Contains(searchString));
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

            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .Include(r => r.Borrower)
                .FirstOrDefaultAsync(r => r.BorrowId == id);

            if (record == null) return NotFound();
            return View(record);
        }

        // GET: Borrowing/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Borrowing/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EquipmentName,BorrowerName,BorrowDate,DueDate,Status,Remarks")] BorrowRecord record)
        {
            if (ModelState.IsValid)
            {
                var equipmentName = record.EquipmentName.Trim();
                var equipment = await _context.Equipments
                    .FirstOrDefaultAsync(e => e.EquipmentName == equipmentName);

                if (equipment == null)
                {
                    equipment = new Equipment { EquipmentName = equipmentName, IsAvailable = false };
                    _context.Equipments.Add(equipment);
                    await _context.SaveChangesAsync();
                }

                var borrowerName = record.BorrowerName.Trim();
                var borrower = await _context.Borrowers
                    .FirstOrDefaultAsync(b => b.BorrowerName == borrowerName);

                if (borrower == null)
                {
                    borrower = new Borrower { BorrowerName = borrowerName };
                    _context.Borrowers.Add(borrower);
                    await _context.SaveChangesAsync();
                }

                record.EquipmentId = equipment.EquipmentId;
                record.BorrowerId = borrower.BorrowerId;
                _context.Add(record);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Borrow record added successfully!";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(record.EquipmentId, record.BorrowerId);
            return View(record);
        }

        // GET: Borrowing/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .Include(r => r.Borrower)
                .FirstOrDefaultAsync(r => r.BorrowId == id);
            if (record == null) return NotFound();

            record.EquipmentName = record.Equipment?.EquipmentName ?? string.Empty;
            record.BorrowerName = record.Borrower?.BorrowerName ?? string.Empty;
            PopulateDropdowns(record.EquipmentId, record.BorrowerId);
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
                    var equipmentName = record.EquipmentName.Trim();
                    var equipment = await _context.Equipments
                        .FirstOrDefaultAsync(e => e.EquipmentName == equipmentName);

                    if (equipment == null)
                    {
                        equipment = new Equipment { EquipmentName = equipmentName, IsAvailable = false };
                        _context.Equipments.Add(equipment);
                        await _context.SaveChangesAsync();
                    }

                    var borrowerName = record.BorrowerName.Trim();
                    var borrower = await _context.Borrowers
                        .FirstOrDefaultAsync(b => b.BorrowerName == borrowerName);

                    if (borrower == null)
                    {
                        borrower = new Borrower { BorrowerName = borrowerName };
                        _context.Borrowers.Add(borrower);
                        await _context.SaveChangesAsync();
                    }

                    record.EquipmentId = equipment.EquipmentId;
                    record.BorrowerId = borrower.BorrowerId;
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
            PopulateDropdowns(record.EquipmentId, record.BorrowerId);
            return View(record);
        }

        // GET: Borrowing/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .Include(r => r.Borrower)
                .FirstOrDefaultAsync(r => r.BorrowId == id);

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
