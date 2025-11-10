using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Part01
{
    public class ProjectConfig : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            // Table Name 
            builder.ToTable("Projects");

            // Id
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id)
                   .UseIdentityColumn(seed: 10, increment: 10);

            // Name
            builder.Property(p => p.Name)
                   .HasColumnType("varchar(50)")
                   .HasDefaultValue("OurProject")
                   .IsRequired();

            // Cost
            builder.Property(p => p.Cost)
                   .HasColumnType("money");
        }
    }
}