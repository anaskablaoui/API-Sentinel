using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class TestController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
