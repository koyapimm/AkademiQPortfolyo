using Microsoft.AspNetCore.Mvc;

namespace AkademiQPortfolyo.ViewComponents
{
    public class AdminScriptsViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }   

    }
}
