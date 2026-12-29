using HelpDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDesk.Infrastructure.Data.Configurations;

public class TicketCategoryConfiguration : IEntityTypeConfiguration<TicketCategory>
{
    public void Configure(EntityTypeBuilder<TicketCategory> builder)
    {
        builder.ToTable("TicketCategories");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Description).HasMaxLength(500);

        builder.Property(t => t.CreatedAt).IsRequired();

        builder.HasData(
            new TicketCategory
            {
                Id = Guid.Parse("F3A59C6A-2FA9-47F0-BF13-71D13F02176A"),
                Name = "Technical Support",
                Description = "Technical issues and troubleshooting",
                CreatedAt = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc)
            },
            new TicketCategory
            {
                Id = Guid.Parse("512F2B9C-C16D-4CD1-A409-0EC5F6A6C7DD"),
                Name = "Account Issues",
                Description = "Account access and authentication",
                CreatedAt = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc)
            },
            new TicketCategory
            {
                Id = Guid.Parse("1944DE46-E965-4B52-9715-2DDFFE77DC1A"),
                Name = "Billing",
                Description = "Payment and billing concerns",
                CreatedAt = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc)
            },
            new TicketCategory
            {
                Id = Guid.Parse("5AF153C2-06AB-4911-8DBC-D7C8C6E75C75"),
                Name = "General Inquiry",
                Description = "General questions and requests",
                CreatedAt = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
