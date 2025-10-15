using BlogSite.Core.LogicModels;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public interface IUserInfoService
    {
        Task<UserInfo> GetCurrentUser();
    }
}
