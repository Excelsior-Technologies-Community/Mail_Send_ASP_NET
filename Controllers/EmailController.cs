using Mail_Send_ASP_NET.Services;
using Microsoft.AspNetCore.Mvc;
using Mail_Send_ASP_NET.Models;

namespace Mail_Send_ASP_NET.Controllers
{
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public IActionResult Send()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Send(EmailViewModel model)
        {
            
            await _emailService.SendEmailAsync(
                model.ToEmail,
                model.Subject,
                model.Description
                );

            TempData["Success"] = "Email Sent SuccessFully!!";
            return RedirectToAction("Send");

        }
    }
}
