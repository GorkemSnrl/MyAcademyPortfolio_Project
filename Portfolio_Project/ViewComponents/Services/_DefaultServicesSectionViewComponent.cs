using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.ViewComponents.ServicesSection
{
    public class _DefaultServicesSectionViewComponent: ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultServicesSectionViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var section=_context.Services.ToList();
            return View(section);
        }
    }
}
