using BlogSite.Core.DbModel;
using BlogSite.Core.DbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public class ImageRepository : IImageRepository
    {
        ApplicationDbContext _context;
        DbSet<BlogImage> _dbset;
        public ImageRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbset = context.Set<BlogImage>();
        }
        public int AddImage(string title, byte[] data)
        {
            var image = new BlogImage()
            {
                Data = data,
                Title = title,
            };
            _dbset.Add(image);
            _context.SaveChanges();
            return image.Id;
        }

        public BlogImage GetImage(int id)
        {
            return _dbset.Find(id);
        }
    }
}
