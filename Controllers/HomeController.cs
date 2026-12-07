
using Microsoft.AspNetCore.Mvc;

namespace ModernApiLab.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult ProcessData(string userId)
        {
            // SIMULATED BUG: Null reference when userId is missing
            string upperId = (userId ?? "Guest").ToUpper();

            ViewData["Message"] = $"Successfully processed User ID: {upperId}";
            return View();
        }
    }
}
