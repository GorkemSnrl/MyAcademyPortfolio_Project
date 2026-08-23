using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.ViewComponents.Experience_Education
{
    public class _DefaultExperienceViewComponent:ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultExperienceViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var experience = _context.Experiences.ToList();
            return View(experience);
        }
    }
}
