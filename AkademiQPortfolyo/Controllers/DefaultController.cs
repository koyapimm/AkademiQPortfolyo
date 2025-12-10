using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
