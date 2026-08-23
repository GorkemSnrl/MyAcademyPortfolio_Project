using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.ViewComponents.SliderSelection
{
    public class _DefaultSliderSectionViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultSliderSectionViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            //Burada Projeleri getirirken kullandığımız teknolojileri de dahil etmesini istedik.Yani inner join işlemi yaptık.
            var values = _context.Projects
                                 .Include(x => x.ProjectTechStacks)
                                     .ThenInclude(y => y.TechStack)
                                 .ToList();

            return View(values);
        }
    }
}
