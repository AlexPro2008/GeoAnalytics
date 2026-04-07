using GeoAnalytics.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoAnalytics.Models.Configurations;
public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        // настройка полей
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");
        builder.Property(e => e.Placement)
            .IsUnicode()
            .HasMaxLength(255)
            .IsRequired().HasColumnName("title");
        builder.Property(e => e.Point)
            .HasColumnType("geography (point)")
            .IsRequired().
             HasColumnName("point");
        // индексация для более оптимизированного поиска
        // пространственных обьектов 
        builder.HasIndex(e => e.Point)
               .HasMethod("GIST");

        

    } // Configure

} // AddressConfiguration

