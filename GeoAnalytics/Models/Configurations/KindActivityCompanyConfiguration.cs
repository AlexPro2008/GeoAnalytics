using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography.X509Certificates;

namespace GeoAnalytics.Models.Configurations.DerivativeConfiguration.KindActivity;
public class KindActivityCompanyConfiguration : IEntityTypeConfiguration<KindActivityCompany>
{
    public void Configure(EntityTypeBuilder<KindActivityCompany> builder)
    {
        // конфигурация
        builder.Property(e => e.Id)
               .IsRequired()
               .HasColumnName("id");
        builder.Property(e => e.Type)
               .IsRequired()
                .HasColumnName("type");              

        builder.Property(e => e.KindActivity)
               .IsRequired()
               .HasMaxLength(255)
               .IsUnicode()
               .HasColumnName("kind_activity");

        // заполняем данные вид деятельности компании
        builder.HasData(
        new { Id = 1, KindActivity = "Разработка программного обеспечения и IT-консалтинг",Type=TypeKindActivity.M,IsDeleted = false },
        new { Id = 2, KindActivity = "Производство промышленных товаров",Type=TypeKindActivity.C ,IsDeleted = false },
        new { Id = 3 , KindActivity = "Транспортировка и складирование товаров", Type=TypeKindActivity.C,IsDeleted = false },
        new { Id = 4, KindActivity = "Розничная торговля",Type = TypeKindActivity.G ,IsDeleted = false },
        new  { Id = 5, KindActivity = "Строительство и ремонт зданий",Type = TypeKindActivity.F, IsDeleted = false }
    );

    } // Configure
} // KindActivityCompanyConfiguration

