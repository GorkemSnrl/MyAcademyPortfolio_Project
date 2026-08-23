using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;

namespace Portfolio_Project.Controllers
{
    public class ProjectTechStacksController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectTechStacksController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var projectTechStacks = _context.ProjectTechStacks.Include(x=>x.Project).Include(y=>y.TechStack).ToList();
            return View(projectTechStacks);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var project = _context.Projects.ToList();
            var techStacks = _context.TechStacks.ToList();

            ViewBag.project = (from projects in project
                               select new SelectListItem
                               {
                                   Text = projects.Name,
                                   Value = projects.Id.ToString()
                               }
                              ).ToList();


            ViewBag.techStacks = (from tech in techStacks
                                  select new SelectListItem
                                  {
                                      Text = tech.Name,
                                      Value = tech.Id.ToString()
                                  }).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(ProjectTechStack projectTechStack)

        {
            _context.ProjectTechStacks.Add(projectTechStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
                
        }
    }
}
