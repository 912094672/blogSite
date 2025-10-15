using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.DbModels
{
    public class Blog
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Author {get;set;}
        public string Status { get; set; }
        public DateTime CreatedDay { get; set; }

        public BlogContent BlogContent { get; set; }

        public bool IsActive()
        {
            return Status != Deactivated;
        }

        public const string Deactivated = "Deactivated";
    }

    
}
