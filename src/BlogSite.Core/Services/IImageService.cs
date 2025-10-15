using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public interface IImageService
    {
        int AddImage(Stream stream, string filename);
        byte[] GetImage(int id);
    }
}
