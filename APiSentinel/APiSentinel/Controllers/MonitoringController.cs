using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class MonitoringController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
