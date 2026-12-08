using Microsoft.AspNetCore.Mvc;

namespace APiSentinel.Controllers
{
    public class OrganisationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
