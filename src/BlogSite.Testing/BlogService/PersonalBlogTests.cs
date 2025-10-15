using BlogSite.Core.LogicModels;
using BlogSite.Core.Repositories;
using BlogSite.Core.Services;
using NUnit.Framework;
using Rhino.Mocks;
using System;
using System.Linq;

namespace BlogSite.Testing.BlogService
{
    
    public class PersonalBlogTests
    {
        IBlogService _service;
        [SetUp]
        public void SetUp()
        {
            var repository = MockObjectFactory.GetInstance<BlogRepository>();
            repository.RemoveAll().Wait();
            _service = MockObjectFactory.GetInstance<IBlogService>();
            SetSampleData(_service);
        }

        [Test]
        public void ShallInsertBlogs()
        {
           
            var summaries = _service.GetBlogSummaries().Result.OrderBy(s => s.Id);

            var firstItem = summaries.First();
            Assertor.AreEqual("Test title1", firstItem.Title);
            Assertor.AreEqual("Test Summary1", firstItem.Summary);
            Assertor.AreEqual("Test User", firstItem.Author);
          
        }

        [Test]
        public void ShallDeleteBlogs() {

            var summaries = _service.GetBlogSummaries().Result.OrderBy(s => s.Id);

            _service.DeleteBlog(summaries.Where(s => s.Title == "Test title1").First().Id);

            var summaries2 = _service.GetBlogSummaries().Result.OrderBy(s => s.Id);

            Assertor.AreEqual(summaries2.Count(), 2);
            Assertor.IsFalse(summaries2.Any(s => s.Title == "Test title1"));

        }
      
        public static void SetSampleData(IBlogService service)
        {
            foreach (var blog in GetBlogDetails())
                service.AddBlog(blog).Wait();
        }        

        static BlogDetail[] GetBlogDetails()
        {
            return new BlogDetail[]
            {
                new BlogDetail()
                {
                    Title = "Test title1",
                    Summary = "Test Summary1",
                    Content = "Test Content1"
                },
                new BlogDetail()
                {
                    Title = "Test title2",
                    Summary = "Test Summary2",
                    Content = "Test Content2"
                },
                new BlogDetail()
                {
                    Title = "Test title3",
                    Summary = "Test Summary3",
                    Content = "Test Content3"
                },
            };
        }
    }
}
