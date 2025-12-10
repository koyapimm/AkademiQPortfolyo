using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.ViewComponents
{
    public class AdminSidebarViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
