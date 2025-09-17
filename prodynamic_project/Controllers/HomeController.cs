using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using prodynamic_project.Models;

namespace prodynamic_project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
