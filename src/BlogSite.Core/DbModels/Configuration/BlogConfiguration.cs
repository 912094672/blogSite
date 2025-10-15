using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogSite.Core.DbModels.Configuration
{
    public class BlogConfiguration : IEntityTypeConfiguration<Blog>
    {
        public void Configure(EntityTypeBuilder<Blog> builder)
        {
            builder.HasKey(b => b.Id);
            builder.HasOne<BlogContent>(b => b.BlogContent).WithOne(c => c.Blog)
                .HasForeignKey<Blog>("ContentId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
