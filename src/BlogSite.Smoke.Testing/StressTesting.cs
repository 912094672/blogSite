using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Internal;
using System.Diagnostics;
using System.Net.Http;

namespace BlogSite.Smoke.Testing
{
    public class StressTesting
    {
        WebFactory _webFactory;
        [SetUp]
        public void Setup()
        {
            _webFactory = new WebFactory();
        }

        [Test]
        public void Test1()
        {
            using (var _client = _webFactory.CreateClient())
            {
               var r =  _client.GetStringAsync("/").Result;

            }
                

        }
        [TearDown]
        public void TearDown()
        {
            _webFactory.Dispose();
        }

        [Test]
        [Ignore("no need to run")]
        public void Test2()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var tasks = Enumerable.Repeat(1, 500).Select(i => Request());
            var suce = Task.WhenAll(tasks.ToArray()).ContinueWith(
                s => {
                    var rs = s.Result;
                    return rs.Count(r => r);
                }).Result;
            sw.Stop();
            
            Assertor.Less(sw.ElapsedMilliseconds, 1000);
            Assertor.Equals(suce, 1000);
            
        }

        public async Task<bool> Request()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (a,b,c,d) => true;
            try
            {
                using (HttpClient httpClient = new HttpClient(handler))
                {
                    httpClient.DefaultRequestHeaders.Add("MockUser", "912094672@qq.com");
                    string s = await httpClient.GetStringAsync("https://127.0.0.1:2548/api/PersonalBlog/list");
                }
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;

        }

        IWebDriver GetWebDriver()
        {
            EdgeOptions opt = new EdgeOptions();
            opt.AcceptInsecureCertificates = true;
            IWebDriver webDriver = new EdgeDriver(opt);
            
            webDriver.Url = "https://localhost:8074/BlogApp";
            if (webDriver.Url.EndsWith("/Login?ReturnUrl=%2FBlogApp"))
            {
                webDriver.FindElement(By.Id("Input_Email")).SendKeys("912094672@qq.com");
                webDriver.FindElement(By.Id("Input_Password")).SendKeys("123Jing!@#");
                webDriver.FindElement(By.ClassName("btn-primary")).Submit();
            }
            return webDriver;
        }
    }
}