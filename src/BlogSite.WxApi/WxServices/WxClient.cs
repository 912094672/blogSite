using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.WxApi.WxServices
{
    public class WxClient:HttpClient,IWxClient
    {
        public WxClient():base() {
            BaseAddress = new Uri("https://qyapi.weixin.qq.com/cgi-bin/");
        }

    }
}
