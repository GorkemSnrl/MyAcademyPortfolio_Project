using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;
using System.Security.Cryptography.X509Certificates;

namespace Portfolio_Project.Controllers
{
    public class EducationController : Controller
    {
        private readonly AppDbContext _context;

        public EducationController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var educations = _context.Educations.ToList();
            return View(educations);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Education education)
        {
            ModelState.Remove("GPA");

            education.GPA = 0;

            if (ModelState.IsValid)
            {
                _context.Educations.Add(education);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(education);
        }

        public IActionResult Delete(int id)
        {
            var del = _context.Educations.Find(id);

            if (del != null)
            {
                _context.Educations.Remove(del);
                _context.SaveChanges();

            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var value = _context.Educations.Find(id);
            if (value == null)
            {
                return RedirectToAction("Index");
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult Update(Education education)
        {
            ModelState.Remove("GPA");
            if (!education.GPA.HasValue)
            {
                education.GPA = 0;
            }

            if (ModelState.IsValid)
            {
                _context.Educations.Update(education);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(education);
        }


    }
}
