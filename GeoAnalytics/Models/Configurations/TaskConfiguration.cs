using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoAnalytics.Models.Configurations;
public class TaskConfiguration : IEntityTypeConfiguration<Models.Entities.Task>
{
    public void Configure(EntityTypeBuilder<Models.Entities.Task> builder)
    {
        // настройка
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(45)
              .IsUnicode()
            .HasColumnName("title");
        builder.Property(e => e.Target)
            .IsRequired()
            .HasMaxLength(60)
              .IsUnicode()
            .HasColumnName("target");
        builder.Property(e => e.PeopleId).IsRequired()
               .HasColumnName("people_id");
        builder.Property(e => e.Description)
               .IsRequired()
               .HasMaxLength(750)
               .IsUnicode()
               .HasColumnName("description");
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);


        // связь с персонами
        builder.HasOne(e => e.People)
               .WithMany(e => e.Tasks)
               .HasForeignKey(e => e.PeopleId);

        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);

        builder.HasData(Enumerable.Range(1, 21).Select(e => new Entities.Task()
        {
             Id = e,
             Title = $"Задача {e}",
             Target = $"Цель ${e}",
             PeopleId = 2,
             CreatedAt = DateTime.UtcNow,
        }));
    } // Configure
} // TaskConfiguration

