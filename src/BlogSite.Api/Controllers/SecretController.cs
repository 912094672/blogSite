using BlogSite.Core.Security;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BlogSite.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecretController:ControllerBase
    {
        [HttpGet]
        public async Task<string> Get()
        {
            return await CredentialManager.GetSecret();
        }
    }
}
