using BlogSite.Core.DbModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BlogSite.Smoke.Testing
{
    public class LoginTest
    {
        WebFactory factory;

        UserManager<IdentityUser> userManager;
        SignInManager<IdentityUser> signInManager;
        [SetUp]
        public void SetUp()
        {
            factory = new WebFactory();
            userManager = factory.Services.GetService<UserManager<IdentityUser>>();
            signInManager = factory.Services.GetService<SignInManager<IdentityUser>>();
        }
        [Test]
        public async Task ChallengeUnauthorizedUser()
        {
            using(var client = factory.CreateClient())
            {
                var content = await client.GetAsync("/api/PersonalBlog/list");
                string body = await content.Content.ReadAsStringAsync();
                Assertor.AreEqual((int)content.StatusCode, 403);

            }
        }

        [Test]
        public async Task UserLogin()
        {
            var res = await userManager.CreateAsync(new IdentityUser() { Email = "test@t.com", UserName="test" },"123Kk!@");
            using (var client = factory.CreateClient())
            {
                var response = await client.GetAsync($"/wxapi/Login/PasswordLogin?username={HttpUtility.UrlEncode("test")}&password={HttpUtility.UrlEncode("123Kk!@")}");
               
                Assertor.AreEqual((int)response.StatusCode, 200);

                response = await client.GetAsync("/api/PersonalBlog/list");
                Assertor.AreEqual((int)response.StatusCode, 200);
            }
        }


        [TearDown]
        public void TearDown()
        {
            userManager.Dispose();
            factory.Dispose();
        }
    }
}
