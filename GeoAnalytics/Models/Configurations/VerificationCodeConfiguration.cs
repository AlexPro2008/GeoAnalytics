using GeoAnalytics.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoAnalytics.Models.Configurations;
public class VerificationCodeConfiguration : IEntityTypeConfiguration<Models.Entities.VerificationCode>
{
    public void Configure(EntityTypeBuilder<Models.Entities.VerificationCode> builder)
    {
        // конфигурация
        // ид
        builder.Property(e => e.Id).IsRequired().HasColumnName("id");

        // код
        builder.Property(e => e.Code).IsRequired()
            .HasColumnName("code");

        // попытки
        builder.Property(e => e.Attempts).IsRequired()
            .HasColumnName("attempts");

        // ид на аккаунт
        builder.Property(e => e.AccountId)
            .IsRequired().HasColumnName("account_id");

        // создан
        builder.Property(e => e.CreatedAt)
               .IsRequired()
               .HasColumnName("created_at");

        // до какого числа и времени
        builder.Property(e => e.ExpiredAt)
               .IsRequired()
               .HasColumnName("expired_at");

        // связь
        builder.HasOne(e => e.Account)
               .WithMany(e => e.VerificationsCode)
               .HasForeignKey(e => e.AccountId);
    } // Configure

} // VerificationCodeConfiguration

