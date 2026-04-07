using GeoAnalytics.Controllers.Service;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.RepositoryGenerationsEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySql.EntityFrameworkCore.Extensions;
using NetTopologySuite.Geometries;

namespace GeoAnalytics.Models.Configuration;


// конфигурация гео-меток
public class CompanyPlaceConfiguration : IEntityTypeConfiguration<CompanyPlace>
{
    // конфигурируем
    public void Configure(EntityTypeBuilder<CompanyPlace> builder)
    {        
        // конфигурация с snack_case
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");
        builder.Property(e => e.Name).IsRequired().HasColumnName("name");
        builder.Property(e => e.IsMain).IsRequired().HasColumnName("is_main");
        builder.Property(e => e.Area).IsRequired().HasColumnName("area");
        builder.Property(e => e.Point)
            .HasColumnType("geography (point)")
            .HasComment("SRID у нас используется 4326 WGS-86")
            .IsRequired().
            HasColumnName("point");
        builder.Property(e => e.CompanyId)
            .IsRequired().HasColumnName("company_id");
        builder.Property(e => e.Type).IsRequired().HasColumnName("type");
        builder.Property(e => e.Description)
            .IsUnicode()
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("description");
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);

                
        // привязка с точками компанией
        builder.HasOne(g => g.Company)
               .WithMany(e => e.CompanyPlaces)
               .HasForeignKey(g => g.CompanyId);

        // индексация для более оптимизированного поиска
        // пространственных обьектов 
        builder.HasIndex(e => e.Point)
               .HasMethod("GIST");

        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);

        // добавляем
        builder.HasData(ImplementCompanyPlaces.CompanyPlaces(40));
    } // Configure
} // GeoPointConfiguration

