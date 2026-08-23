using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;
using Portfolio_Project.Data.Entities;

namespace Portfolio_Project.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
        private readonly AppDbContext _context;

        public DefaultController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SendMessage(UserMessage userMessage) {
            _context.UserMessages.Add(userMessage);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
