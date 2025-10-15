using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.DbModels
{
    public class BlogContent
    {
        public int Id { get; set; }
        public string Content { get; set; }

        public Blog Blog { get; set; }
    }
}
