using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_code_first_approach.NewFolder;

namespace task_code_first_approach.Configurations
{
    public class CustomersConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FirstName)
                .HasColumnType("nvarchar(50)");

            builder.Property(c => c.LastName)
                .HasColumnType("nvarchar(50)");

            builder.Property(c => c.Email)
                .HasColumnType("nvarchar(150)");

            builder.HasIndex(c => c.Email)
                .IsUnique();

            builder.Property(c => c.SignupDate)
                .HasColumnType("date");
        }
    }
}
