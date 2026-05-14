using Microsoft.AspNetCore.Mvc;
using EquipmentBorrowingSystem.Data;

namespace EquipmentBorrowingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalRecords   = _context.BorrowRecords.Count();
            ViewBag.Borrowed       = _context.BorrowRecords.Count(r => r.Status == "Borrowed");
            ViewBag.Returned       = _context.BorrowRecords.Count(r => r.Status == "Returned");
            ViewBag.Overdue        = _context.BorrowRecords.Count(r => r.Status == "Overdue");
            return View();
        }
    }
}
