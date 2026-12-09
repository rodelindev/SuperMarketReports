using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("sale");

        builder.Property(x => x.Id)
            .HasColumnName("id_sale")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ClientId)
            .HasColumnName("id_client");

        builder.Property(x => x.UserId)
            .HasColumnName("id_user");

        builder.Property(x => x.DateTime)
            .HasColumnName("datetime")
            .HasColumnType("timestamp without time zone");

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasColumnType("numeric");

        builder.Property(x => x.Tax)
            .HasColumnName("tax")
            .HasColumnType("numeric");

        builder.Property(x => x.Enabled)
            .HasColumnName("enabled")
            .IsRequired();

        builder.HasOne(x => x.Client)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.ClientId);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.UserId);
    }
}