using BlogSite.Core.DbModel;
using BlogSite.Core.DbModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BlogSite.Core.DbModel
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext() { 
       
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }

        public DbSet<UserRoles> LocalUserRoles { get; set; }

        public DbSet<Blog> Blogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.UseCollation("SQL_Latin1_General_CP1_CI_AS");
            base.OnModelCreating(builder);
            builder.Entity<UserRoles>().HasOne<IdentityUser>(e => e.User).WithMany().HasForeignKey("UserId").IsRequired(false);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
           

        }
    }
}
