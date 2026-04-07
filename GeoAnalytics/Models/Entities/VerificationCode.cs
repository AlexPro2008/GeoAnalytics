using GeoAnalytics.Models.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization;

namespace GeoAnalytics.Models.Entities;
[EntityTypeConfiguration(typeof(VerificationCodeConfiguration))]
public class VerificationCode
{
    // Ид
    public int Id { get; set; }

    // Ид пользователя
    public int AccountId { get; set; }
    public virtual Account Account { get; set; } = default!;

    // код
    public int Code { get; set; }

    // попытки     - для
    // ограничения количества попыток ввода
    // кода пользователем 
    public int Attempts { get; set; } = 5;

    // дата и время 
    public DateTime ExpiredAt { get; set; }

    // создания
    public DateTime CreatedAt { get; set; }

} // Codes

