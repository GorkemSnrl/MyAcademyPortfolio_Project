using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.ViewComponents.Education
{
    public class _DefaultEducationViewComponent: ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultEducationViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var education = _context.Educations.ToList();
            return View(education);
        }
    }
}
