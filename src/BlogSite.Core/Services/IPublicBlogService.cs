using BlogSite.Core.LogicModels;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public interface IPublicBlogService
    {
        Task<BlogDetail> GetBlogDetail(int id);
    }
}
