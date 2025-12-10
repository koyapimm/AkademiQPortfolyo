using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.Controllers
{
    public class ExperienceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        //Create method

        public IActionResult CreateExperince()
        {
            return View();
        }

        //Update method

        public IActionResult UpdateExperince()
        {
            return View();

        }

        //Delete method

        public IActionResult DeleteExperince()
        {
            return View();
        }
    }
}
