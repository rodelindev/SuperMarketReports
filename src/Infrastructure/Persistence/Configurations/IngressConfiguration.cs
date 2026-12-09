using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class IngressConfiguration : IEntityTypeConfiguration<Ingress>
{
    public void Configure(EntityTypeBuilder<Ingress> builder)
    {
        builder.ToTable("ingress");

        builder.Property(x => x.Id)
            .HasColumnName("id_ingress")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ProviderId)
            .HasColumnName("id_provider");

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

        builder.Property(x => x.SerialNumber)
            .HasColumnName("serial_number")
            .IsRequired();

        builder.Property(x => x.Enabled)
            .HasColumnName("enabled")
            .IsRequired();

        builder.HasOne(x => x.Provider)
            .WithMany(x => x.Ingresses)
            .HasForeignKey(x => x.ProviderId);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Ingresses)
            .HasForeignKey(x => x.UserId);
    }
}