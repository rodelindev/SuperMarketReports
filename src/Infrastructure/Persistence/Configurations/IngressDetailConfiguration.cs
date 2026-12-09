using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class IngressDetailConfiguration : IEntityTypeConfiguration<IngressDetail>
{
    public void Configure(EntityTypeBuilder<IngressDetail> builder)
    {
        builder.ToTable("ingress_detail");

        builder.HasKey(x => new
        {
            x.IngressId,
            x.ProductId
        });

        builder.Property(x => x.IngressId)
            .HasColumnName("id_ingress");

        builder.Property(x => x.ProductId)
            .HasColumnName("id_product");

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(x => x.Cost)
            .HasColumnName("cost")
            .HasColumnType("numeric");

        builder.HasOne(x => x.Ingress)
            .WithMany(x => x.IngressDetails)
            .HasForeignKey(x => x.IngressId);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.IngressDetails)
            .HasForeignKey(x => x.ProductId);
    }
}