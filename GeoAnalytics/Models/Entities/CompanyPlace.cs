using GeoAnalytics.Models.Configuration;
using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeoAnalytics.Models.Entities;
// Данная сущность представляет географическую точки
// относящиеся к предприятию
// Например: офисы, склады, филиалы и т.д.
[EntityTypeConfiguration(typeof(CompanyPlaceConfiguration))]
public class CompanyPlace : ITrackingEntityChange
{
     // ИД
     public int Id { get; set; }

    // геометрически координаты
    public Point Point { get; set; } = default!;
    // Главная точка 
    public bool IsMain { get; set; }

    // название метки
    public string Name { get; set; } = "";

    // описание каждой метки
    public string? Description { get; set; } = string.Empty;

    // площадь распространения
    public int Area { get; set; }

    // тип 
    public TypeCompanyPlace Type { get; set; }
    
    // ид точки предприятия
    public int CompanyId { get; set; }
    public virtual Company Company { get; set; } = default!;
       

    // для мягкого удаления 
    public bool IsDeleted { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
} // GeoPoint

