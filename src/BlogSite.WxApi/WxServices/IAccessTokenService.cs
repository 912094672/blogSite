using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.WxApi.WxServices
{
    public interface IAccessTokenService
    {
        string AccessToken { get; }
    }
}
