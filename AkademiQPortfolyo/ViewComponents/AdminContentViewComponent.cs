using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.ViewComponents
{
    [ViewComponent(Name = "AdminContent")]
    public class AdminContentViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}