using Microsoft.AspNetCore.Mvc;
using HandyGo.web.Data;
using HandyGo.web.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace HandyGo.web.Controllers
{
    public class RequestServicesController : Controller
    {
        private readonly AppDbContext _context;

        public RequestServicesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            return View();
        }


        //smart matching in find technichian

        [HttpPost]
        public IActionResult Create(string ServiceType, string Address)
        {
            var clientId = HttpContext.Session.GetInt32("UserId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            // 1️⃣ هات الفنيين المناسبين
            var technicians = _context.Users
                .Where(u => u.Role == "Technician"
                         && u.Category == ServiceType
                         && u.Skills != null)
                .ToList();

            if (!technicians.Any())
            {
                ViewBag.Error = "No technicians available right now.";
                return View();
            }

            // 2️⃣ اختار أقل واحد عليه طلبات
            var selectedTech = technicians
                .OrderBy(t =>
                    _context.Requests.Count(r =>
                        r.TechnicianId == t.Id &&
                        r.Status == "Pending"))
                .First();

            // 3️⃣ أنشئ الطلب
            var request = new Request
            {
                ClientId = clientId.Value,
                TechnicianId = selectedTech.Id,
                ServiceType = ServiceType,
                Address = Address,
                Status = "Pending"
            };

            _context.Requests.Add(request);
            _context.SaveChanges();

            return RedirectToAction("Index", "Profile");
        }
        [HttpPost]
        public IActionResult CreateDirect(int TechnicianId, string ServiceType, string Address)
        {
            var clientId = HttpContext.Session.GetInt32("UserId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var request = new Request
            {
                ClientId = clientId.Value,
                TechnicianId = TechnicianId,
                ServiceType = ServiceType,
                Address = Address,
                Status = "Pending"
            };

            _context.Requests.Add(request);
            _context.SaveChanges();

            // بعد الحفظ، يرجع العميل على بروفايله مباشرة
            return RedirectToAction("Index", "Profile");
        }

    }
}
