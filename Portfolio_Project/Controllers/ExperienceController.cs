using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;

namespace Portfolio_Project.Controllers
{
    public class ExperienceController : Controller
    {

        private readonly AppDbContext _context;

        public ExperienceController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ıtem = _context.Experiences.ToList();
            return View(ıtem);
        }
        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var value = _context.Experiences.Find(id);
            return View(value);

        }
        [HttpPost]
        public IActionResult UpdateExperience(Experience experince)
        {

            _context.Experiences.Update(experince);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CreateExperience()
        {

            return View();

        }
        [HttpPost]
        public IActionResult CreateExperience(Experience experience)
        {
            _context.Experiences.Add(experience);
            _context.SaveChanges();
            return View("Index");
        }

        public IActionResult DeleteExperience(int id)
        {
            var del = _context.Experiences.Find(id);
            if (del != null)
            {
                _context.Experiences.Remove(del);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
