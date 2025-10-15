using BlogSite.WxApi.WxServices;
using Lamar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.WxApi
{
    public class Registry : ServiceRegistry
    {
        public Registry()
        {
            ForSingletonOf<IAccessTokenService>().Use<AccessTokenService>();
            ForSingletonOf<IJsapiTicketService>().Use<JsapiTicketService>();
            ForSingletonOf<IJwtService>().Use(new JwtService(JwtService.ReadWriteRsa()));
        }
    }
}
