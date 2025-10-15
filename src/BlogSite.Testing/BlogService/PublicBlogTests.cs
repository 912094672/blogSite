using BlogSite.Core.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Testing.BlogService
{
    public class PublicBlogTests
    {
        IBlogService personalBlogService;
        [SetUp]
        public void SetUp()
        {
            personalBlogService = MockObjectFactory.GetInstance<IBlogService>();
            PersonalBlogTests.SetSampleData(personalBlogService);
            
        }
        [Test]
        public void ShallGetDetails()
        {
            var service = MockObjectFactory.GetInstance<IPublicBlogService>();
            var id = personalBlogService.GetBlogSummaries().Result.Min(s => s.Id);

            var detail = service.GetBlogDetail(id).Result;
            Assertor.AreEqual("Test title1", detail.Title);
            Assertor.AreEqual("Test Summary1", detail.Summary);
            Assertor.AreEqual("Test User", detail.Author);
            Assertor.AreEqual("Test Content1", detail.Content);
        }

        [Test]
        public void ShallUpdateBlogs()
        {
            var service = MockObjectFactory.GetInstance<IPublicBlogService>();
            var id = personalBlogService.GetBlogSummaries().Result.Min(s => s.Id);

            var detail = service.GetBlogDetail(id).Result;

            detail.Summary = "Modified Summary";
            detail.Content = "Modified Content";

            personalBlogService.UpdateBlog(detail);

            var detail2 = service.GetBlogDetail(id).Result;

            Assertor.AreEqual("Test title1", detail2.Title);
            Assertor.AreEqual("Modified Summary", detail2.Summary);
            Assertor.AreEqual("Modified Content", detail2.Content);
        }

    }
}
