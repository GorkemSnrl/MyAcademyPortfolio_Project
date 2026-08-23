using Microsoft.AspNetCore.Mvc;
using Portfolio_Project.Data.Context;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Portfolio_Project.Controllers
{
    public class UserMessageController : Controller
    {

    private readonly AppDbContext _context;

        public UserMessageController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string filter)
        {
            ViewBag.UnreadCount = _context.UserMessages.Count(x => x.IsRead == false);

            var query=_context.UserMessages.AsQueryable();
            if (filter=="read")
            {
                query = query.Where(x => x.IsRead == true);
            }
            else if (filter == "unread")
            {
                query=query.Where(x=>x.IsRead==false);
            }

            var messages = await query.ToListAsync();
            return View(messages);
        }

        public IActionResult Detail(int id)
        {
            var message = _context.UserMessages.Find(id);
            if(message == null)
            {
                return View("Error");
            }
            if (!message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
              
            }
            return View(message);
        }

        public IActionResult Delete(int id)
        {
            var del=_context.UserMessages.Find(id);
            //null değer değilse bu işlemi yap.
            if (del != null)
            {
                _context.UserMessages.Remove(del);
                _context.SaveChanges();
            }
            
            return RedirectToAction("Index");
        }

       
    }
}
