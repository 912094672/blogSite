using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.DbModels
{
    public class BlogImage
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public byte[] Data { get; set; }
    }
}
