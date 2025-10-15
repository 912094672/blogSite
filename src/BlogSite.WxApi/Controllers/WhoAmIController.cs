using BlogSite.WxApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogSite.WxApi.Controllers
{
    [Route("wxapi/[controller]")]
    [ApiController]
    public class WhoAmIController : ControllerBase
    {
        UserManager<IdentityUser> _userManager;
        public WhoAmIController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }
        [Route("")]
        [HttpGet]
        [Authorize]
        public async Task<UserInfo> GetUserInfo()
        {
            var identity = await _userManager.FindByNameAsync(User.Identity.Name);
            UserInfo result = new UserInfo()
            {
                Name = identity.UserName,
                Email = identity.Email,

            };
            var logins = await _userManager.GetLoginsAsync(identity);
            
            result.WxUserId = logins.FirstOrDefault(l => l.LoginProvider == "WX")?.ProviderKey??"";
            return result;
        }
    }
}
