using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
