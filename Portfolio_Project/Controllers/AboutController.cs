using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;

namespace Portfolio_Project.Controllers

{

    public class AboutController : Controller
    {
        private readonly AppDbContext _context;

        public AboutController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var about= _context.Abouts.FirstOrDefault();
            return View(about);
        }

        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateAbout(About about) { 
            _context.Abouts.Add(about); 
           int result= _context.SaveChanges();
            if (result > 0)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("", "Hakkımda bilgisi eklenemedi");
                return View(about);
            }
           
        }
        public IActionResult UpdateAbout(int id)
        {
            var about=_context.Abouts.Find(id);
            return View(about);
        }
        [HttpPost]
        public IActionResult UpdateAbout(About about)
        {
            _context.Abouts.Update(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAbout(int id)
        {
            var about=_context.Abouts.Find(id);
            _context.Abouts.Remove(about);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }


    }
}
