using BlogSite.Core.DbModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Testing
{
    public class MockContext : ApplicationDbContext
    {
        public MockContext():base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("MyDb");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
