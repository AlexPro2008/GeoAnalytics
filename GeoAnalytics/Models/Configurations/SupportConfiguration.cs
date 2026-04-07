using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoAnalytics.Models.Configurations;
public class SupportConfiguration : IEntityTypeConfiguration<Models.Entities.Support>
{
    // конфигурируем
    public void Configure(EntityTypeBuilder<Models.Entities.Support> builder)
    {
        // св-ва
        builder.Property(e => e.Id).IsRequired()
               .HasColumnName("id");
        // тема
        builder.Property(e => e.Theme).IsRequired()
               .HasColumnName("theme");
        // описание
        builder.Property(e => e.Description)
               .IsRequired()
               .IsUnicode()
               .HasColumnName("description");
        // статус
        builder.Property(e => e.Status)
               .IsRequired()
               .HasColumnName("status");
        // почта
        builder.Property(e => e.Email)
               .IsRequired()
               .IsUnicode()
               .HasColumnName("email");

        // ответ
        builder.Property(e => e.Response)
               .HasColumnName("response");

        // отслеживания добавление удаление изменения
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);

    } // Configure

} // SupportConfiguration

