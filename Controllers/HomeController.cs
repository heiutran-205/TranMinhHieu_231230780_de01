using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TranMinhHieu_231230780_de01.Models;

namespace TranMinhHieu_231230780_de01.Controllers
{
    public class tmhHomeController : Controller
    {
        private readonly ILogger<tmhHomeController> _logger;

        public tmhHomeController(ILogger<tmhHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult tmhIndex()
        {
            return View();
        }

        public IActionResult tmhPrivacy()
        {
            return View();
        }
        public IActionResult tmhContact()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
