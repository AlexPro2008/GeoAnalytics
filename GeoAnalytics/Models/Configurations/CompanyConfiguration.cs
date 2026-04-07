using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using GeoAnalytics.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.Repository;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.RepositoryGenerationsEntities;


namespace GeoAnalytics.Models.Configuration;
// конфигурация точки компании
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{  

    public void Configure(EntityTypeBuilder<Company> builder)
    {
        // перевод наименований полей в snack_case
        // а также конфигурация
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");

        // наименование компании
        builder.Property(e => e.Name).IsRequired().HasColumnName("name")
                .HasMaxLength(100).IsUnicode();
        // описание
        builder.Property(e => e.Description)
             .HasColumnName("description")
             .HasMaxLength(1000)
             .IsUnicode()
             .IsRequired();
        // ид на предприниметеля
        builder.Property(e => e.PeopleId).IsRequired().HasColumnName("people_id");
        // ид на вид деятельности
        builder.Property(e => e.KindActivityId).IsRequired().HasColumnName("kind_activity_id");
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);



        // связь с владельцем компании
        builder.HasOne(c => c.People)
               .WithMany(p => p.Companies)
               .HasForeignKey(c => c.PeopleId);

        // связь с видом деятельности компании
        builder.HasOne(c => c.KindActivity)
               .WithMany(e => e.Companies)
               .HasForeignKey(c => c.KindActivityId);

        // добавляем данные
        builder.HasData(ImplementCompanies.Companies(10));
    } // Configure
} // class InfoCompanyConfiguration

