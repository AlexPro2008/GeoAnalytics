using GeoAnalytics.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace GeoAnalytics.Models;

// контекст базы данных 
public class GeoAnalyticContext : DbContext
{
    #region Сущности                

    // множество точек компании
    public DbSet<CompanyPlace> CompanyPlaces => Set<CompanyPlace>();

    // множество информации о компании
    public DbSet<Company> Companies => Set<Company>();
    

    // множество людей
    public DbSet<People> Peoples => Set<People>();

    // множество аккаунтов
    public DbSet<Account> Accounts => Set<Account>();

    // вид деятельности
    // компании
    public DbSet<KindActivityCompany> KindActivitiesCompany => Set<KindActivityCompany>();
   

  
    // Адреса
    public DbSet<Address> Addresses => Set<Address>();
      


    // Задачи
    public DbSet<Models.Entities.Task> Tasks => Set<Entities.Task>();

    // История аналитики 
    public DbSet<AnalysisHistory> AnalysisHistory => Set<Entities.AnalysisHistory>();

    // Поддержка
    public DbSet<Support> Supports => Set<Models.Entities.Support>();

    #endregion

    // конструктор
    public GeoAnalyticContext(DbContextOptions<GeoAnalyticContext> options) : base(options)
    {
        // создание бд             
        // Database.EnsureDeleted();
        Database.EnsureCreated();
    } // GeoAnalyticContext
} // GeoAnalyticContext
