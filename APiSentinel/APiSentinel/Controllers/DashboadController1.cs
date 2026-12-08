using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class DashboadController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
