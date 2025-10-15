using BlogSite.WxApi.Models;
using JasperFx.CodeGeneration.Frames;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace BlogSite.WxApi.WxServices
{
    public class JsapiTicketService : ExpireTokenServiceBase, IJsapiTicketService
    {
        IAccessTokenService _accessTokenService;
        IWxClient _wxClient;
        public JsapiTicketService(IAccessTokenService accessTokenService, IWxClient wxClient)
        {
            _accessTokenService = accessTokenService;
            _wxClient = wxClient;
        }

        protected override void SetAccessToken()
        {
            var accessToken = _accessTokenService.AccessToken;
            Dictionary<string, string> param = new Dictionary<string, string>() {
                { "access_token", accessToken }
            };
            string url = QueryHelpers.AddQueryString("get_jsapi_ticket", param);
            var result = _wxClient.GetStringAsync(url).Result;
            ProcessResult(result);
        }

        void ProcessResult(string result)
        {
            var obj = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
            _accessToken = obj["ticket"].ToString();
            SetExpire(obj["expires_in"].ToString());
        }

        public JssdkConfig GetConfigOptions()
        {
            JssdkConfig config = new JssdkConfig();
            config.JsApiList = new();
            config.Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
            config.NonceStr = GetRandomString(8);
            config.AppId = AccessTokenService.CorpId;
            config.Ticket = AccessToken;
            config.Url = "https://api.epam.net.cn:8080/Wx";
            SetSigniture(config);
            return config;
        }

        private static readonly string ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
       "abcdefghijklmnopqrstuvwxyz" +
       "0123456789";

        string GetRandomString(int length)
        {
            Random random = new Random();
            StringBuilder builder = new StringBuilder(length);

            for (int i = 0; i < length; ++i)
            {
                int index = random.Next(ALPHABET.Length);

                builder.Append(ALPHABET[index]);
            }

            return builder.ToString();
        }

        void SetSigniture(JssdkConfig config)
        {
            var code = $"jsapi_ticket={AccessToken}&noncestr={config.NonceStr}&timestamp={config.Timestamp}&url={config.Url}";
            using (var sha1 = SHA1.Create())
            {
                config.Signature = Convert.ToHexString(sha1.ComputeHash(Encoding.UTF8.GetBytes(code))).ToLower();
            }
        }
    }
}
