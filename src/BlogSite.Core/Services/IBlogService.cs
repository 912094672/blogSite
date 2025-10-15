using BlogSite.Core.LogicModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogSummary>> GetBlogSummaries();
        Task AddBlog(BlogDetail detail);
        Task UpdateBlog(BlogDetail blogDetail);
        Task DeleteBlog(int id);
    }
}
