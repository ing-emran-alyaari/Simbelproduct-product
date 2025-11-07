
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simbelproduct.Data;
using System.Data;
using System.Threading.Tasks;


namespace Simbelproduct.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private int UserId = 1;
        private string UserName = "emran";
        public HomeController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            
        }
        public async Task<IActionResult> Index()
        {
            TempData["userId"]=55;
            TempData["ouserName"]="eeeeee";

            CookieOptions cookieOptions = new CookieOptions();
            cookieOptions.Expires = DateTime.UtcNow.AddSeconds(10);
            Response.Cookies.Append("userId", UserId.ToString(),cookieOptions);
            Response.Cookies.Append("UserName", UserName ,cookieOptions);
            var categories = await _applicationDbContext.Category.Include(x=>x.products.Take(5 )).ToListAsync();
            return View(categories);
        }
    }
}