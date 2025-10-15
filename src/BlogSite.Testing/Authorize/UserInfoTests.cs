using NUnit.Framework;
using Microsoft.AspNetCore.Identity;
using BlogSite.Core.DbModel;
using BlogSite.Core.Repositories;
using System.Linq;

namespace BlogSite.Testing.Authorize
{
    public class UserInfoTests
    {
        MockContext context;

        IUserRoleRepository userRoleRepository;
        [SetUp]
        public void SetUp()
        {
            context = new MockContext();

            var identity = new IdentityUser("Jingda");
            context.Users.Add(identity);

            context.LocalUserRoles.Add(new UserRoles() { User = identity, Role = "admin" });
                
            context.SaveChanges();

            userRoleRepository = new UserRoleRepository(context);
        }

        [Test]
        public void ShallGetUserRole()
        {
            Assertor.AreEqual("admin", userRoleRepository.GetUserRoleAsync("Jingda").Result.Role);
        }
    }
}
