using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TheWorld.Models;
using TheWorld.Services;
using TheWorld.ViewModels;

namespace TheWorld.Controllers
{
    public class HomeController : Controller
    {
        private IMailService _mailService;
        private IConfigurationRoot _config;
        private IWorldRepository _repository;
        private ILogger<HomeController> _logger;

        public HomeController(IMailService mailService, IConfigurationRoot config, IWorldRepository repository, ILogger<HomeController> logger)
        {
            _mailService = mailService;
            _config = config;
            _repository = repository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactViewModel model)
        {
            if (model.Email.Contains("aol.com"))
            {
                // lol
                ModelState.AddModelError("", "We don't support AOL addresses");
            }

            if (ModelState.IsValid)
            {
                _mailService.SendMail(
                    _config["MailSettings:ToAddress"],
                    model.Email,
                    $"Contact Page from {model.Name}",
                    model.Message);

                ViewBag.UserMessage = "Message Sent";
                ModelState.Clear();
            }
            else
            {
                // validation error, show form again
            }

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
