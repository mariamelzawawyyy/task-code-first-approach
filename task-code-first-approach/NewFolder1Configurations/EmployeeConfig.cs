using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_code_first_approach.NewFolder;

namespace task_code_first_approach.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.FirstName)
                .HasColumnType("nvarchar(50)");

            builder.Property(e => e.LastName)
                .HasColumnType("nvarchar(50)");

            builder.HasMany(e => e.Employees)
                .WithOne(e => e.Manager)
                .HasForeignKey(e => e.ManagerId);
        }
    }
}