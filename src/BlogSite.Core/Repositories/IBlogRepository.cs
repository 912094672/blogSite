

using BlogSite.Core.DbModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public interface IBlogRepository
    {
        Task<IEnumerable<Blog>> GetBlogs(string Author);
        Task AddBlog(Blog blog);

        Task UpdateBlog(Blog blog);
        Task RemoveBlog(int Id);

        Task<Blog> GetById(int id);

        Task DeleteById(int id);

    }
}
