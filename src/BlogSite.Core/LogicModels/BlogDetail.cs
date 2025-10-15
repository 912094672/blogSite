using BlogSite.Core.DbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.LogicModels
{
    public class BlogDetail : BlogSummary
    {
        public BlogDetail():base()
        {
        }
        public BlogDetail(Blog blog):base(blog)
        {
            Content = blog.BlogContent.Content;
        }

        public string Content { get; set; }

        public Blog GetBlog()
        {
            var blog = new Blog()
            {
                Id = Id,
                Title = Title,
                Summary = Summary
            };
            blog.BlogContent = new BlogContent()
            {
                Content = Content
            };
            return blog;
        }
    }
}
