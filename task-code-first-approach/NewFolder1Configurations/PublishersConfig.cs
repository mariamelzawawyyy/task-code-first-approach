using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_code_first_approach.NewFolder;

namespace task_code_first_approach.NewFolder1Configurations
{
    public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
    {
        public void Configure(EntityTypeBuilder<Publisher> builder)
        {
            builder.Property(p => p.PublisherName)
                .HasColumnType("nvarchar(150)");

            builder.Property(p => p.Country)
                .HasColumnType("nvarchar(100)");
        }
    }
}