using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.ViewComponents
{
    public class AdminHeadViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
