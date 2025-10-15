using BlogSite.Core.DbModel;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        ApplicationDbContext _context;

        public UserRoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserRoles> GetUserRoleAsync(string userName)
        {
            return await Task<UserRoles>.Run(() =>
            _context.LocalUserRoles.Where(r => r.User.UserName == userName).FirstOrDefault());
        }
    }
}
