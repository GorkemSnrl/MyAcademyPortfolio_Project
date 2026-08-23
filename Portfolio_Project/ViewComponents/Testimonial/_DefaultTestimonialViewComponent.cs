using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.ViewComponents.Testimonial
{
    public class _DefaultTestimonialViewComponent: ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultTestimonialViewComponent(AppDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var testimonial = _context.Testimonials.ToList();
            return View(testimonial);
        }
    }
}
