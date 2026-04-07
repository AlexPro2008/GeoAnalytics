using GeoAnalytics.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoAnalytics.Models.Configurations;
public class AnalysisHistoryConfiguration :
    IEntityTypeConfiguration<AnalysisHistory>
{

    // конфигурируем
    public void Configure(EntityTypeBuilder<AnalysisHistory> builder)
    {
        // конфигурация 
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");
        builder.Property(e => e.Concurrency)
               .IsRequired().HasColumnName("concurrency");
        builder.Property(e => e.Distance).IsRequired()
            .HasColumnName("distance");
        builder.Property(e => e.Uniqueness)
               .IsRequired().HasColumnName("uniqueness");
        builder.Property(e => e.Density)
               .IsRequired().HasColumnName("density");
        builder.Property(e => e.Total)
                .IsRequired()
                .HasColumnName("total");
        builder.Property(e => e.Accept)
                .IsRequired()
                .HasColumnName("accept");

        builder.Property(e => e.PeopleId)
                .IsRequired()
                .HasColumnName("people_id");
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);

        // индексация для более оптимизированного поиска
        // пространственных обьектов 
        builder.HasIndex(e => e.Point)
               .HasMethod("GIST");

        // связь с предпринимателем
        builder.HasOne(e => e.People)
               .WithMany(e => e.AnalysisHistories)
               .HasForeignKey(e => e.PeopleId);

        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);
    } // Configure
} // AnalysisHistoryConfiguration

