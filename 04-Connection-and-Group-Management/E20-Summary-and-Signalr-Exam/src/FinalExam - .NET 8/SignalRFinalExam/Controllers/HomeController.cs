using Microsoft.AspNetCore.Mvc;
using SignalRFinalExam.Models;
using System.Diagnostics;

namespace SignalRFinalExam.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
