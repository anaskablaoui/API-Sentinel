using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class ApiController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
