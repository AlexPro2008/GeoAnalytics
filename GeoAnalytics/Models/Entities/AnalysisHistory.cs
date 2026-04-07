using GeoAnalytics.Models.Configurations;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeoAnalytics.Models.Entities;
// Аналитика история
[EntityTypeConfiguration(typeof(AnalysisHistoryConfiguration))]
public class AnalysisHistory : ITrackingEntityChange
{
    // ИД
    public int Id { get; set; }

    // точка
    public Point Point { get; set; } = default!;

    // Оценка конкуренции
    public double Concurrency { get; set; }

    // Оценка дистанции 
    public double Distance { get; set; }
    // Оценка плотности
    public double Density { get; set; }
    // Оценка уникальности
    public double Uniqueness { get; set; }

    // Общая оценка
    public double Total { get; set; }

    // Принята ли 
    public bool Accept { get; set; }

    // Кто делал аналитику 
    public int PeopleId { get; set; }
    public virtual People People { get; set; } = default!;

    // для мягкого удаления 
    public bool IsDeleted { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

} // AnalysisHistory