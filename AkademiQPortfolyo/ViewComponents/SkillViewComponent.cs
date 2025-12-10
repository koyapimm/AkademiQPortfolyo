using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.ViewComponents
{
    public class SkillViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
