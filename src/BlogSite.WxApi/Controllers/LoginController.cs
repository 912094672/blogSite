using BlogSite.WxApi.WxServices;
using BlogSite.WxApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogSite.WxApi.Controllers
{
    [Route("/wxapi/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        IWxLoginService _loginService;

        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        IJwtService _jwtService;
        public LoginController(IWxLoginService loginService,

            SignInManager<IdentityUser> signInManager, 
            UserManager<IdentityUser> userManager,
            IJwtService jwtService)
        {
            _loginService = loginService;
            _signInManager = signInManager;
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<string> Login(string code)
        {
            var user = await _loginService.GetWxUserId(code);
            var signInResult = await _signInManager.ExternalLoginSignInAsync("WX", user.UserId, true);
            if(signInResult.Succeeded)
            {
                return "OK";
            }
            throw new UnauthorizedAccessException("Account Not Binded");
        }

        [Route("jwt")]
        [HttpGet]
        public async Task<string> Jwt([FromQuery]string jwt) 
        { 
            var username = _jwtService.GetUserNameByJwt(jwt);
            var identity = await _userManager.FindByNameAsync(username);
            await _signInManager.SignInAsync(identity, true);
            return "OK";
        
        }

        [Route("PasswordLogin")]
        [HttpGet]
        public async Task<bool> PasswordLogin([FromQuery]UserDto user)
        {

            var result = await _signInManager.PasswordSignInAsync(user.UserName, user.Password, true, false);
           
            if(result.Succeeded)
            {
                return true;
            }
            throw new Exception("login failed");
        }

        [Authorize]
        [Route("bind")]
        [HttpGet]
        public async Task<string> TryBind(string code)
        {
            var wxUser = await _loginService.GetWxUserId(code);
            var identity = await _userManager.GetUserAsync(this.User);

            var logins = await _userManager.GetLoginsAsync(identity);
            if (logins.Any( l => l.LoginProvider == "WX" && l.ProviderKey == wxUser.UserId)) 
            {
                return "OK";
            }
            var addResult = await _userManager.AddLoginAsync(identity, wxUser.ExternalLoginInfo);
            if(addResult.Succeeded)
            {
                return "OK";
            }
            throw new Exception("failed to add");
        }

        
    }
}
