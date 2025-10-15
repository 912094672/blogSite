using BlogSite.Core.Exceptions;
using BlogSite.Core.LogicModels;
using BlogSite.Core.Repositories;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public class BlogService:IBlogService
    {
        readonly IBlogRepository _blogRepository;
        readonly IUserInfoService _userInfoService;
        readonly ILogger _logger;
        
        public BlogService(IBlogRepository blogRepository, IUserInfoService userInfoService,ILogger<BlogService> logger)
        {
            _blogRepository = blogRepository;
            _userInfoService = userInfoService;
            _logger = logger;
        }

        public async Task<IEnumerable<BlogSummary>> GetBlogSummaries()
        {
            _logger.LogDebug("summary visited");
            var list = await _blogRepository.GetBlogs(GetUserName());
            return list.Select(b => new BlogSummary(b));
        }

        public async Task AddBlog(BlogDetail blogDetail)
        {
            var blog = blogDetail.GetBlog();
            blog.Author = GetUserName();
            blog.CreatedDay = System.DateTime.Now;
            await _blogRepository.AddBlog(blog);
        }

        public async Task UpdateBlog(BlogDetail blogDetail)
        {
            await AssertUser(blogDetail);
            await _blogRepository.UpdateBlog(blogDetail.GetBlog());
        }

        public async Task DeleteBlog(int id)
        {
            await _blogRepository.DeleteById(id);
        }

        async Task AssertUser(BlogDetail blogDetail)
        {
            var blog = await _blogRepository.GetById(blogDetail.Id);
            if (GetUserName() != blog.Author)
                throw new InvalidUserException();
        }

        string GetUserName()
        {
            return _userInfoService.GetCurrentUser().Result.Name;
        }

    }
}
