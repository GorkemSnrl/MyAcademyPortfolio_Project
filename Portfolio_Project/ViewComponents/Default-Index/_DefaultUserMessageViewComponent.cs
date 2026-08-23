using Microsoft.AspNetCore.Mvc;

namespace Portfolio_Project.ViewComponents.Default_Index
{
    public class _DefaultUserMessageViewComponent: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
