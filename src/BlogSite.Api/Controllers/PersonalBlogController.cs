using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BlogSite.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PersonalBlogController : Controller
    {
        readonly IBlogService _blogService;
        IImageService _imageService;

        public PersonalBlogController(IBlogService blogService, IImageService imageService)
        {
            _blogService = blogService;
            _imageService = imageService;
        }

        [HttpGet]
        [Route("list")]
        public Task<IEnumerable<BlogSummary>> GetBlogSummaries()
        {
            return _blogService.GetBlogSummaries();
        }

        [HttpPost]
        [Route("add")]
        public async Task<string> Add(BlogDetail blogDetail)
        {
            await _blogService.AddBlog(blogDetail);
            return "OK";
        }

        [HttpPut]
        [Route("update")]
        public async Task<string> Update(BlogDetail blogDetail)
        {
            await _blogService.UpdateBlog(blogDetail);
            return "OK";
        }

        [HttpPut]
        [Route("delete/{id}")]
        public async Task<string> Delete(int id)
        {
            await _blogService.DeleteBlog(id);
            return "OK";
        }

        [HttpPost]
        [Route("upload")]
        public int Upload(List<IFormFile> file)
        {
            var file1 = file.First();
            var id = _imageService.AddImage(file1.OpenReadStream(), file1.Name);
            return id;
        }

        [HttpGet]
        [Route("img/{id}")]
        public IActionResult GetImage(int id)
        {
            var bytes = _imageService.GetImage(id);
            return File(bytes, "image/png");
        }
    }
}
