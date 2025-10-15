using BlogSite.WxApi.Models;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;


namespace BlogSite.WxApi.WxServices
{
    public class WxLoginService:IWxLoginService
    {
        IWxClient _client;
        IAccessTokenService _accessTokenService;
        public WxLoginService(IWxClient wxClient, IAccessTokenService accessTokenService) { 
            _client = wxClient;
            _accessTokenService = accessTokenService;
        }

        public async Task<WxUserId> GetWxUserId(string code)
        {
            var accessToken = _accessTokenService.AccessToken;

            Dictionary<string, string> param = new Dictionary<string, string>(){{"access_token",accessToken },
                { "js_code",code},
                { "grant_type","authorization_code"},
                { "debug","1"}
            };
            string url = QueryHelpers.AddQueryString("miniprogram/jscode2session", param);
            var result = await _client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<WxUserId>(result);
        }

        

    }
}
