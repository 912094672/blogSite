using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.DbModels.Configuration
{
    public class ImageConfiguration: IEntityTypeConfiguration<BlogImage>
    {
      
        public void Configure(EntityTypeBuilder<BlogImage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Data);
        }
    }
}
