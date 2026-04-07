using GeoAnalytics.Models.Repository;
using GeoAnalytics.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using GeoAnalytics.Models.Enums;

namespace GeoAnalytics.Models.Configuration;


// таблица для паролей
public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    // конфигурируем
    public void Configure(EntityTypeBuilder<Account> builder)
    {

        // конфигурация
        // ид
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");

        // статус
        builder.Property(e => e.Status).IsRequired().HasColumnName("status");

        // ид на персону 
        builder.Property(e => e.PeopleId).IsRequired().HasColumnName("people_id");

        // почта
        builder.Property(e => e.Email)
               .IsRequired()
                .IsUnicode()
                .HasMaxLength(50)
               .HasColumnName("email");

        // логин
        builder.Property(e => e.Username)
            .HasMaxLength(128).IsRequired()
            .HasColumnName("username");

        // каждый логин должен быть уникальным
        builder.HasIndex(s => s.Username)
                .IsUnique();

        // пароль
        builder.Property(e => e.Password)
               .HasMaxLength(255)
               .IsUnicode()
               .IsRequired().HasColumnName("password");


        // отслеживание сущности наимнование полей
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.DeletedAt).HasColumnName("deleted_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        builder.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        // для отображение сущности после мягкого удаления      
        builder.HasQueryFilter(s => !s.IsDeleted);
        // связь
        builder.HasOne(s => s.People)
               .WithOne(s => s.Account)
               .HasForeignKey<Account>(p => p.PeopleId);

      

        // добавляем
        builder.HasData(Enumerable.Range(1, 19)
            .Select(e =>
        {
            var check = e == 11;
            var data = new Account()
            {
                Id = e,
                PeopleId = e,                
                Email= "oyasko19111974@gmail.com",
                Status = check ? Status.Admin : Status.Enterpriser,
                Username =  !check ? $"user{e}" : "admin",
                Password =  BCrypt.Net.BCrypt.HashPassword($"pass{e}"),
                CreatedAt = DateTime.Now,
            };
            return data;
        }));
    } // Configure
} // AccountConfiguration

