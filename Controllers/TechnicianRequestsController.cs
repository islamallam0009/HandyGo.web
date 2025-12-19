using Microsoft.AspNetCore.Mvc;
using HandyGo.web.Data;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace HandyGo.web.Controllers
{
    public class TechnicianRequestsController : Controller
    {
        private readonly AppDbContext _context;

        public TechnicianRequestsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var techId = HttpContext.Session.GetInt32("UserId");
            if (techId == null)
                return RedirectToAction("Login", "Account");

            var requests = _context.Requests
                .Where(r => r.TechnicianId == techId && r.Status == "Pending")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(requests);
        }


        //offer reject
        [HttpPost]
        public IActionResult Accept(int id)
        {
            var request = _context.Requests.Find(id);
            if (request == null)
                return NotFound();

            request.Status = "Accepted";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            var request = _context.Requests.Find(id);
            if (request == null)
                return NotFound();

            request.Status = "Rejected";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}

