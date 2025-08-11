using IdentityChatEmailApp.Context;
using IdentityChatEmailApp.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityChatEmailApp.Controllers
{
    public class MessageController : Controller
    {
        private readonly EmailContext _emailContext;
        private readonly UserManager<AppUser> _userManager;
        public MessageController(EmailContext emailContext, UserManager<AppUser> userManager)
        {
            _emailContext = emailContext;
            _userManager = userManager;
        }
        public async Task<IActionResult> SendBox(string search)
        {
            ViewBag.page = "Gönderilen Mesajlar";

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            string emailvalue = user.Email;

            var messages = _emailContext.Messages
                .Where(x => x.SenderEmail == emailvalue && x.IsDeleted == false);

            if (!string.IsNullOrEmpty(search))
            {
                messages = messages.Where(x =>
                    x.Subject.Contains(search) ||
                    x.ReceiverEmail.Contains(search) ||
                    x.MessageDetail.Contains(search));
            }

            var sendMessageList = await messages
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(sendMessageList);
        }

        [HttpGet]
        public IActionResult CreateMessage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            string senderEmail = values.Email;
            message.SenderEmail = senderEmail;
            message.IsRead = false;
            message.SendDate = DateTime.Now;
            _emailContext.Messages.Add(message);
            _emailContext.SaveChanges();

            TempData["MessageSent"] = true; //  SweetAlert için flag
            return RedirectToAction("SendBox");
        }
        public async Task<IActionResult> MessageDetail(int id)
        {
            var message = await _emailContext.Messages.FirstOrDefaultAsync(m => m.MessageId == id);
            if (message == null)
            {
                return NotFound();
            }
            return View(message);
        }

        public async Task<IActionResult> Inbox(string search)
        {
            ViewBag.page = "Gelen Mesajlar";

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var userMail = user.Email;

            ViewBag.email = user.Email;
            ViewBag.name = user.Name + " " + user.Surname;

            var messages = _emailContext.Messages
                .Where(x => x.ReceiverEmail == userMail).Where(y => y.IsDeleted == false);

            if (!string.IsNullOrEmpty(search))
            {
                messages = messages.Where(x =>
                    x.Subject.Contains(search) ||
                    x.SenderEmail.Contains(search) ||
                    x.MessageDetail.Contains(search));
            }

            var messageList = await messages.OrderByDescending(x => x.SendDate).Where(y => y.IsDeleted == false).ToListAsync();
            return View(messageList);
        }
       
    }
}
