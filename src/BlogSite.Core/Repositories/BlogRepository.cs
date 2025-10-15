
using BlogSite.Core.DbModel;
using BlogSite.Core.DbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BlogSite.Core.Repositories
{
    public class BlogRepository : IBlogRepository, IPublicBlogRepository
    {
        public ApplicationDbContext _applicationDbContext;
        public DbSet<Blog> _blogs;
        public DbSet<BlogContent> _contents;
        public BlogRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            _blogs = _applicationDbContext.Set<Blog>();
        }
        public async Task AddBlog(Blog blog)
        {
            _blogs.Add(blog);
            await SaveAsync();
        }

        public async Task<IEnumerable<Blog>> GetBlogs(string Author)
        {

            return await _blogs.Where(b => b.Author == Author && b.Status != Blog.Deactivated).ToListAsync();

        }


        public async Task<Blog> GetById(int id)
        {
            return await _blogs.FirstAsync(b => b.Id == id);
        }

        public async Task<Blog> GetDetailById(int id)
        {
            return await _blogs.Include(b => b.BlogContent).FirstAsync(b => b.Id == id);
        }

        public async Task RemoveBlog(int id)
        {
            var b = await GetById(id);
            _blogs.Remove(b);
            await SaveAsync();
        }

        public async Task RemoveAll()
        {
            _blogs.RemoveRange(_blogs);
            await SaveAsync();
        }


        public async Task UpdateBlog(Blog blog)
        {
            var update = await GetDetailById(blog.Id);
            update.Title = blog.Title;
            update.Summary = blog.Summary;
            update.BlogContent.Content = blog.BlogContent.Content;
            await SaveAsync();
        }

        async Task SaveAsync()
        {
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
             var blog = await GetDetailById(id);
            blog.Status = Blog.Deactivated;
            await _applicationDbContext.SaveChangesAsync();
        }
    }
}
