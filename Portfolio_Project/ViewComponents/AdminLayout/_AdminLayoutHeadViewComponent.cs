using Microsoft.AspNetCore.Mvc;

namespace Portfolio_Project.ViewComponents.AdminLayout
{
    public class _AdminLayoutHeadViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
