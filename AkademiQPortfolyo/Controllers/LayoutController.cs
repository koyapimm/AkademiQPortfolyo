using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.Controllers
{
    public class LayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
