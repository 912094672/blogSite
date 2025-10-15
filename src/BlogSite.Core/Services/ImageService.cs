using BlogSite.Core.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Services
{
    public class ImageService:IImageService
    {
        IImageRepository _imageRepository;
        public ImageService(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        public int AddImage(Stream stream, string filename)
        {
            return _imageRepository.AddImage(filename, GetBytes(stream));
        }

        public byte[] GetImage(int id)
        {
            var image = _imageRepository.GetImage(id);
            return image.Data;
        }

        byte[] GetBytes(Stream stream)
        {
            var length = Convert.ToInt32(stream.Length);
            byte[] bytes = new byte[length];
            stream.ReadExactly(bytes, 0, length);
            return bytes; 
        }
    }
}
