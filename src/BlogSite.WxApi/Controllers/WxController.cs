
using BlogSite.WxApi.Models;
using BlogSite.WxApi.WxServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace BlogSite.WxApi.Controllers
{
    [Route("Wx")]
    [Authorize]
    public class WxController : Controller
    {
        IJsapiTicketService _jsapiTicketService;
        IJwtService _jwtService;
        public WxController(IJsapiTicketService jsapiTicketService,IJwtService jwtService)
        {
            _jsapiTicketService = jsapiTicketService;
            _jwtService = jwtService;

        }
        public IActionResult Index()
        {
            string jwt = _jwtService.CreateJwtByUsername(User.Identity.Name);
            ViewData["jwt"] = WebUtility.UrlEncode(jwt);
            return View(_jsapiTicketService.GetConfigOptions());
        }
    }
}
