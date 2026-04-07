using GeoAnalytics.Models.Configurations;
using GeoAnalytics.Models.Configurations.DerivativeConfiguration.KindActivity;
using GeoAnalytics.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Bcpg;

namespace GeoAnalytics.Models.Entities;
// Вид деятельности у компании
[EntityTypeConfiguration(typeof(KindActivityCompanyConfiguration))]
public class KindActivityCompany
{
    // ИД
    public int Id { get; set; }

    // Название вида деятельности
    public string KindActivity { get; set; } = "";

    // Тип вида деятельности 
    public TypeKindActivity Type { get; set; }

    // (1:M) вид деятельности ко многим компаниям
    public virtual ICollection<Company> Companies { get; set; } = [];

} // KindActivityCompany


