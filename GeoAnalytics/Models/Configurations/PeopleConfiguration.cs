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


namespace GeoAnalytics.Models.Configuration;
public class PeopleConfiguration : IEntityTypeConfiguration<People>
{ 


    public void Configure(EntityTypeBuilder<People> builder)
    {
        // конфигурация в snack_case
        // ид
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");
        // имя
        builder.Property(e => e.Name).HasMaxLength(25)
            .IsRequired().HasColumnName("name");
        // фамилия
        builder.Property(e => e.Surname)
            .HasMaxLength(30)
            .IsRequired()
            .HasColumnName("surname");
        // отчество
        builder. Property(e => e.Patronymic)
            .HasMaxLength(40)
            .IsRequired()
            .HasColumnName("patronymic");

        // паспорт
        builder.Property(e => e.Passport)
               .IsRequired()
               .HasColumnName("passport");
  
        // номер телефона
        builder
         .Property(p => p.PhoneNumber)
         .HasMaxLength(25)
         .IsUnicode()
         .IsRequired().HasColumnName("phone_number");


        // путь фотографии 
        builder
         .Property(p => p.Path)
         .HasMaxLength(255)
         .IsUnicode()
         .HasColumnName("path");

        
        // гендер
        builder.Property(e => e.Gender).HasColumnName("gender");

       
        // отслеживание сущности наименование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);

        // заполнения      
        builder.HasData(ImplementPeoples.GetPeoples(19));

    } // Configure
} // class PeopleConfiguration

