using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.DbModel
{
    public class UserRoles
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public virtual IdentityUser User { get; set; }
    }
}
