using BlogSite.Core.DbModels;
using System;

namespace BlogSite.Core.LogicModels
{
    public class BlogSummary
    {
        public BlogSummary() { }
        public BlogSummary(Blog blog)
        {
            Id = blog.Id;
            Title = blog.Title;
            Summary = blog.Summary;
            Author = blog.Author;
            CreatedDay = blog.CreatedDay.ToString("yyyy-MM-dd");
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Author { get; set; }
        public string CreatedDay { get; set; }

    }
}
