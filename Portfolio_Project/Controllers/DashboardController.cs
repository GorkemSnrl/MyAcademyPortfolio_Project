using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;

namespace Portfolio_Project.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
          
            ViewBag.TotalExperiences = _context.Experiences.Count();
            ViewBag.TotalSkills = _context.Skill.Count();

            ViewBag.ActiveSkills = _context.Skill.Count(x => x.IsActive); 

          
            ViewBag.TotalProjects = _context.Projects.Count();
            ViewBag.UnreadMessages = _context.UserMessages.Count(x => !x.IsRead);

            return View();
        }
    }
}