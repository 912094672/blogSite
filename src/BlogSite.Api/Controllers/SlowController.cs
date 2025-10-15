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
    public class SlowController
    {
        [Route("{id}")]
        [HttpGet]
        public async Task<string> Get(int id)
        {
            await Task.Delay(id *  1000);
            return $"Slept {id} sec";
        }
    }
}
