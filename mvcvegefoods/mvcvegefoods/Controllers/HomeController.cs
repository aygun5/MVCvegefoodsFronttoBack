using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcvegefoods.Data;

namespace mvcvegefoods.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var homeinfo = await _context.HomeInfos.FirstOrDefaultAsync();
            return View(homeinfo);
        }

    }
}
