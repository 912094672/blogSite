using BlogSite.Core.DbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public interface IImageRepository
    {
        int AddImage(string title, byte[] data);

        BlogImage GetImage(int id);
    }
}
