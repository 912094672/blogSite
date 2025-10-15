using BlogSite.Core.DbModel;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public interface IUserRoleRepository
    {
        Task<UserRoles> GetUserRoleAsync(string UserId);
    }
}
