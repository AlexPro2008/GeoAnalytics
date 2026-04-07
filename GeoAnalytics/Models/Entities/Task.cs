using GeoAnalytics.Models.Configuration;
using GeoAnalytics.Models.Configurations;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;

namespace GeoAnalytics.Models.Entities;
// Текущие задачи работника
[EntityTypeConfiguration(typeof(TaskConfiguration))]

public class Task : ITrackingEntityChange
{
    // Ид
    public int Id { get; set; }

    // Наименование задачи
    public string Title { get; set; } = "";

    // Цель задачи
    public string Target { get; set; } = "";

    // Описание 
    public string Description { get; set; } = "";


    // ид человека
    public int PeopleId { get;set; }
    public virtual Entities.People People { get; set; } = default!;
   
    
    // отслеживание
    public bool IsDeleted { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

} // TaskOffice

