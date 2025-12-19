using HandyGo.web.Data;
using HandyGo.web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HandyGo.web.Controllers
{
    public class OffersController : Controller
    {
        private readonly AppDbContext _context;

        public OffersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var plumbers = _context.Users
                .Where(u => u.Role == "Technician" && u.Category == "Plumber")
                .ToList();

            var electricians = _context.Users
                .Where(u => u.Role == "Technician" && u.Category == "Electrician")
                .ToList();

            var acTechnicians = _context.Users
                .Where(u => u.Role == "Technician" && u.Category == "AC")
                .ToList();

            ViewBag.Plumbers = plumbers;
            ViewBag.Electricians = electricians;
            ViewBag.AC = acTechnicians;

            return View();
        }

        // طلب فني من offers
        [HttpPost]
        public IActionResult RequestService(int technicianId)
        {
            var clientId = HttpContext.Session.GetInt32("UserId");

            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var request = new Request
            {
                ClientId = clientId.Value,
                TechnicianId = technicianId,
                ServiceType = "General",
                Address = "Not Provided Yet",
                Status = "Pending"
            };

            _context.Requests.Add(request);
            _context.SaveChanges();

            return RedirectToAction("Index", "Profile");
        }


    }
}

