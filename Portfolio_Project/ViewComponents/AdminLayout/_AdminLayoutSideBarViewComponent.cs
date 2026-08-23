using Microsoft.AspNetCore.Mvc;

namespace Portfolio_Project.ViewComponents.AdminLayout
{
    public class _AdminLayoutSideBarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {

            ViewBag.fullname = HttpContext.Session.GetString("fullname");

            return View();
        }
    }
}
