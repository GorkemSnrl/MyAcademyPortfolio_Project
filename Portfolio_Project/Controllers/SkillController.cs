using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;

public class SkillController : Controller
{
    private readonly AppDbContext _context;

    public SkillController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Skills()
    {
        var values = _context.Skill.ToList();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateSkill()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateSkill(Skills skill)
    {
      
        _context.Skill.Add(skill);
        _context.SaveChanges();
        return RedirectToAction("Skills");
    }

    public IActionResult DeleteSkill(int id)
    {
        var value = _context.Skill.Find(id);
        if (value != null)
        {
            _context.Skill.Remove(value);
            _context.SaveChanges();
        }
        return RedirectToAction("SKills");
    }

    [HttpGet]
    public IActionResult UpdateSkill(int id)
    {
        var value = _context.Skill.Find(id);
        return View(value);
    }

    [HttpPost]
    public IActionResult UpdateSkill(Skills skill)
    {
        _context.Skill.Update(skill);
        _context.SaveChanges();
        return RedirectToAction("Skills");
    }
}