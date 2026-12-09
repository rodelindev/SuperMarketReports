using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class SaleDetailConfiguration : IEntityTypeConfiguration<SaleDetail>
{
    public void Configure(EntityTypeBuilder<SaleDetail> builder)
    {
        builder.ToTable("sale_detail");

        builder.Property(x => x.Id)
            .HasColumnName("id_sale_detail")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.SaleId)
            .HasColumnName("id_sale");

        builder.Property(x => x.ProductId)
            .HasColumnName("id_product");

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(x => x.SalePrice)
            .HasColumnName("sale_price")
            .HasColumnType("numeric");

        builder.Property(x => x.Discount)
            .HasColumnName("discount")
            .HasColumnType("numeric");

        builder.HasOne(x => x.Sale)
            .WithMany(x => x.SaleDetails)
            .HasForeignKey(x => x.SaleId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.SaleDetails)
            .HasForeignKey(x => x.ProductId);
    }
}