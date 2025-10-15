using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogSite.UI.Controllers
{
    public class BlogAppController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }
    }
}
