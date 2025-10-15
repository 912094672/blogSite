using BlogSite.Core.DbModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public interface IPublicBlogRepository
    {
        Task<Blog> GetDetailById(int id);
    }
}
