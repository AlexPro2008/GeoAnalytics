using GeoAnalytics.Models.Configurations;
using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;
namespace GeoAnalytics.Models.Entities;
[EntityTypeConfiguration(typeof(SupportConfiguration))]
public class Support : ITrackingEntityChange
{
    // Ид
    public int Id { get; set; }

    // Тема письма
    public string Theme { get; set; } = "";

    // описание
    public string Description { get; set; } = "";

    // почта
    public string Email { get; set; } = "";

    // ответ администратора
    public string? Response { get; set; } = "";

    // статус решения заявки
    public StatusResult Status { get; set; }

    // для отслеживания сущности
    // добавление
    public DateTime? CreatedAt { get; set; }

    // изменение
    public DateTime? UpdatedAt { get; set; }

    // удаление (мягкое)
    public DateTime? DeletedAt { get; set; }

    // удалена ли
    public bool IsDeleted { get; set; }
} // Support

