using IdentityChatEmailApp.Context;
using IdentityChatEmailApp.Entities;
using IdentityChatEmailApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace IdentityChatEmailApp.Controllers
{
    public class ProfileController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly UserManager<Message> _messageManager;
        public ProfileController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> ProfileDetail(string search)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            ViewBag.name = user.Name;
            ViewBag.surname = user.Surname;
            ViewBag.email = user.Email;
            ViewBag.phone = user.PhoneNumber;
            ViewBag.city = user.City;

            ViewBag.InboxCount = _context.Messages.Count(x => x.ReceiverEmail == user.Email);
            ViewBag.SentCount = _context.Messages.Count(x => x.SenderEmail == user.Email);
            ViewBag.unreadCount = _context.Messages.Count(x => x.ReceiverEmail == user.Email && !x.IsRead);

            // Arama uygulaması
            var unreadMessages = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && !x.IsRead);

            if (!string.IsNullOrWhiteSpace(search))
            {
                unreadMessages = unreadMessages.Where(x =>
                    x.Subject.Contains(search) ||
                    x.MessageDetail.Contains(search) ||
                    x.SenderEmail.Contains(search));
            }

            var result = unreadMessages.OrderByDescending(x => x.SendDate).ToList();

            return View(result);
        }


        public async Task<IActionResult> MessageDetail()
        {
            var currentUser = await _userManager.FindByNameAsync(User.Identity.Name);
            //var values1 = await _messageManager.FindByNameAsync(User.Identity.Name);

            var unreadMessages = _context.Messages
                                   .Where(m => m.ReceiverEmail == currentUser.Email && m.IsRead == false)
                                   .ToList();
            //ViewBag.receiveremail = values1.ReceiverEmail;
            //ViewBag.date = values1.SendDate;
            //ViewBag.messagedetail = values1.MessageDetail;
        

            return View(unreadMessages);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var model = new UserProfileViewModel
            {
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                City = user.City
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            user.Name = model.Name;
            user.Surname = model.Surname;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.City = model.City;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction("ProfileDetail");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }




    }
}
