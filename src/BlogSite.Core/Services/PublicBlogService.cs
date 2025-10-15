using BlogSite.Core.DbModels;
using BlogSite.Core.LogicModels;
using BlogSite.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public class PublicBlogService:IPublicBlogService
    {
        IPublicBlogRepository _publicBlogRepository;
        public PublicBlogService(IPublicBlogRepository publicBlogRepository)
        {
            _publicBlogRepository = publicBlogRepository;
        }

        public async Task<BlogDetail> GetBlogDetail(int id)
        {
            return new BlogDetail(await _publicBlogRepository.GetDetailById(id));
        }
    }
}
