using GeoAnalytics.Models.Configuration;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;

namespace GeoAnalytics.Models.Entities;
// Отдел каждой части компании
[EntityTypeConfiguration(typeof(CompanyConfiguration))]
public class Company : ITrackingEntityChange
{
    // ИД
    public int Id { get; set; }

    // Название компании
    public string Name { get; set; } = string.Empty;

    // Описание компании
    public string Description { get; set; } = string.Empty;

    // ид вида деятельности
    public int KindActivityId { get; set; }
    public virtual KindActivityCompany KindActivity { get; set; } = default!;

    // гео-точка (1:n)
    public virtual ICollection<CompanyPlace> CompanyPlaces 
    { get; set; } = [];

  
    // владелец
    public int PeopleId { get; set; }

    public virtual People People { get; set; } = default!;
        
    

    // для отслеживания сущности
    public bool IsDeleted { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

} // Company

