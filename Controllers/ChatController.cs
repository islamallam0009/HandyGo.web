using HandyGo.web.Data;
using HandyGo.web.Models;
using HandyGo.web.Models;
using HandyGo.web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HandyGo.web.Controllers
{
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int requestId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var messages = _context.Messages
                .Where(m => m.RequestId == requestId)
                .OrderBy(m => m.SentAt)
                .ToList();

            ViewBag.RequestId = requestId;
            ViewBag.UserId = userId;

            return View(messages);
        }

        [HttpPost]
        public IActionResult Send(int requestId, string text)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var message = new Message
            {
                RequestId = requestId,
                SenderId = userId.Value,
                Text = text
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Index", new { requestId });
        }
        public IActionResult Inbox()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var inbox = _context.Requests
                .Where(r => r.ClientId == userId || r.TechnicianId == userId)
                .Select(r => new ChatInboxVM
                {
                    RequestId = r.Id,
                    Status = r.Status,
                    LastMessage = _context.Messages
                        .Where(m => m.RequestId == r.Id)
                        .OrderByDescending(m => m.SentAt)
                        .Select(m => m.Text)
                        .FirstOrDefault(),

                    LastMessageTime = _context.Messages
                        .Where(m => m.RequestId == r.Id)
                        .OrderByDescending(m => m.SentAt)
                        .Select(m => m.SentAt)
                        .FirstOrDefault(),

                    OtherUserName = r.ClientId == userId
                        ? r.Technician.Name
                        : r.Client.Name
                })
                .ToList();

            return View(inbox);
        }

    }
}
