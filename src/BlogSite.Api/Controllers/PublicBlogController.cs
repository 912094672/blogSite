
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicBlogController : Controller
    {
        IPublicBlogService _publicBlogService;

        public PublicBlogController(IPublicBlogService publicBlogService)
        {
            _publicBlogService = publicBlogService;
        }

        [Route("detail/{id}")]
        [HttpGet]
        public Task<BlogDetail> GetBlogDetail(int id)
        {
            return _publicBlogService.GetBlogDetail(id);
        }
        
    }
}
