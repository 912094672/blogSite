using BlogSite.Core.LogicModels;
using BlogSite.Core.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public class UserInfoService:IUserInfoService
    {

        public IHttpContextAccessor _httpContextAccessor;

        public IUserRoleRepository _userRoleRepository;

        public UserInfoService(IHttpContextAccessor httpContextAccessor, IUserRoleRepository userRoleRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<UserInfo> GetCurrentUser()
        {
            var user = _httpContextAccessor.HttpContext.User.Identity.Name;
            UserInfo userInfo = new UserInfo { Name = user };

            var userRole = await _userRoleRepository.GetUserRoleAsync(user);
            userInfo.Role = userRole?.Role ?? "Normal";
            return userInfo;
        }
    }
}
