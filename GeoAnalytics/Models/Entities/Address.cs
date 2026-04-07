using GeoAnalytics.Models.Configurations;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;


namespace GeoAnalytics.Models.Entities;
// Хранения адресов 
// Которые были получены с Яндекса
// то есть кеш
[EntityTypeConfiguration(typeof(AddressConfiguration))]
public class Address 
{
    // Ид
    public int Id { get; set; }

    // Наименования адреса
    public string Placement { get; set; } = "";

    // точка
    public Point Point { get; set; } = default!;
   
} // Address

