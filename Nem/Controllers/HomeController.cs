using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nem.Models;

namespace Nem.Controllers
{
    public class HomeController : Controller
    {
        

        public IActionResult Index()
        {
            return View();
        }

        
    }
}
