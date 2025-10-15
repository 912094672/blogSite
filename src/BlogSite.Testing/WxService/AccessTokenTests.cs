using BlogSite.WxApi.WxServices;
using Rhino.Mocks;
using System;
using System.Threading.Tasks;


namespace BlogSite.Testing.WxService
{
    public class AccessTokenTests
    {
        [Test]
        [Ignore("external dependence")]
        public void ShallGetAccessToken()
        {
            var service = MockObjectFactory.GetInstance<IAccessTokenService>();
            var token = service.AccessToken;
        }

        [Test]
        public void ShallBeSingleton() {
            var service = MockObjectFactory.GetInstance<IAccessTokenService>();
            var service2 = MockObjectFactory.GetInstance<IAccessTokenService>();

            Assert.That(Object.ReferenceEquals(service,service2), Is.True);
        }

        
        [Test]
        public void ShallGetJsApiTicket()
        {
            string expected = "bxLdikRXVbTPdHSM05e5u5sUoXNKd8-41ZO3MhKoyN5OfkWITDGgnr2fwJ0m9E8NYzWKVZvdVtaUgWvsdshFKA";
            IWxClient client = MockRepository.GenerateStub<IWxClient>();
            IAccessTokenService accessTokenService = MockRepository.GenerateStub<IAccessTokenService>();
            client.Expect(c => c.GetStringAsync(null)).IgnoreArguments()
                .Return(Task.FromResult($$"""
                     {
                        "errcode":0,
                        "errmsg":"ok",
                        "ticket":"{{expected}}",
                        "expires_in":7200
                    }
                    """))
                .Repeat.Any();
            var serivce = new JsapiTicketService(accessTokenService, client);
            Assertor.AreEqual(serivce.AccessToken,expected);
            var a = serivce.AccessToken;
            a = serivce.AccessToken;
            a = serivce.AccessToken;

            Assertor.AreEqual(client.GetArgumentsForCallsMadeOn(c => c.GetStringAsync(null)).Count, 1);

        }
    }
}
