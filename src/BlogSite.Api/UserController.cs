using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BlogSite.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        readonly IUserInfoService _userInfoService;
        public UserController(IUserInfoService userInfoService)
        {
            _userInfoService = userInfoService;
        }

        [HttpGet]
        public async Task<UserInfo> GetUserInfo()
        {
            return await _userInfoService.GetCurrentUser();
        }


    }
}
