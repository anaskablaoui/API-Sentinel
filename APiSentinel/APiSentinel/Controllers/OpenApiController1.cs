using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class OpenApiController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
