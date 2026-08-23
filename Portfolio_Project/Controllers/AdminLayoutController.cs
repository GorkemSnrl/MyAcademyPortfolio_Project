using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio_Project.Controllers
{
   
    public class AdminLayoutController : Controller
    {
        public IActionResult Layout()
        {
            return View();
        }

        public PartialViewResult Head() {
            return PartialView();
        }

    }
}
