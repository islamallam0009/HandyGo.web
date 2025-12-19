using HandyGo.web.Data;
using HandyGo.web.Data;
using HandyGo.web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace HandyGo.web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // عرض بروفايل المستخدم الحالي
        public IActionResult Index()
{
    var userId = HttpContext.Session.GetInt32("UserId");

    if (userId == null)
        return RedirectToAction("Login", "Account");

    var user = _context.Users.Find(userId);

    if (user == null)
        return RedirectToAction("Login", "Account");

    var requests = _context.Requests
        .Where(r => r.ClientId == user.Id)
        .OrderByDescending(r => r.CreatedAt)
        .ToList();

    ViewBag.Requests = requests;

    return View(user);
}


        // عرض بروفايل أي مستخدم
        public IActionResult Details(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            return View(user);
        }



        //get edit

        [HttpGet]
        public IActionResult Edit()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId);
            return View(user);
        }


        //post

        [HttpPost]
        public IActionResult Edit(User model, IFormFile imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId);
            if (user == null)
                return NotFound();

            user.Name = model.Name;
            user.Phone = model.Phone;

            if (user.Role == "Technician")
            {
                user.Skills = model.Skills;
                user.Certificates = model.Certificates;
            }

            // 📸 رفع الصورة
            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName);
                var fileName = $"user_{user.Id}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot/images/profiles", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                imageFile.CopyTo(stream);

                user.ImagePath = "/images/profiles/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult View(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            return View(user);
        }


    }
}

