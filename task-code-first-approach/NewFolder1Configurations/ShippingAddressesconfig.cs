using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_code_first_approach.NewFolder;

namespace task_code_first_approach.Configurations
{
    public class ShippingAddressConfiguration
        : IEntityTypeConfiguration<ShippingAddress>
    {
        public void Configure(EntityTypeBuilder<ShippingAddress> builder)
        {
            builder.HasKey(sa => sa.CustomerId);

            builder.Property(sa => sa.AddressLine)
                .HasColumnType("nvarchar(200)");

            builder.Property(sa => sa.City)
                .HasColumnType("nvarchar(100)");

            builder.Property(sa => sa.PostalCode)
                .HasColumnType("nvarchar(20)");

            builder.HasOne(sa => sa.Customer)
                .WithOne(c => c.ShippingAddress)
                .HasForeignKey<ShippingAddress>(sa => sa.CustomerId);
        }
    }
}