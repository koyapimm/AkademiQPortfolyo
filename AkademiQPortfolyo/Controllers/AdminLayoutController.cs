using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
