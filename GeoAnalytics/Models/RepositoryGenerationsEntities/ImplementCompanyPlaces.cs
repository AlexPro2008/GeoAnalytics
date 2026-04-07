using GeoAnalytics.Models.Dtoes.Analysis;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Enums;
using NetTopologySuite.Geometries;

namespace GeoAnalytics.Models.RepositoryGenerationsEntities;
public static class ImplementCompanyPlaces
{
    // словарь
    private static readonly Dictionary<TypeCompanyPlace, string>
         TypeName = new()
    {
             { TypeCompanyPlace.Office,"Офис" },
             { TypeCompanyPlace.Warehouse,"Склад" },
             { TypeCompanyPlace.Factory,"Завод" },
             { TypeCompanyPlace.Store,"Магазин" },
    };

    // ф-н для описания

    // генерация точки
    // старт 48.0, 37.8020
    public static CompanyPlace CompanyPlace(int id)
    {
        // генерация типа 
        int random = Random.Shared.Next(1,4);
        // генерация точки по долготе
        // 0.200
        string randX = $"48,0{
             Random.Shared.Next(800,900)}";
        // генерация точки по широте
        // 0.0100
        string randY = $"37,8{Random.Shared
            .Next(500,700)}";
        // генерация площади
        int randArea = Random.Shared.Next(2, 9);
               
        // ид подобора компании
        var randCompany = id <= 5 ? 1 : id >= 12
             ? 2 : id >= 20 ? 3 : id >= 30 ? 4 : 5;
        
        // SRID 4326 использует меркаторную модель
        // стандарта
        // WGS-84
        // обьект
        CompanyPlace companyPlace = new()
        {
            Id = id,
            Point = new(double.Parse(randX),
            double.Parse(randY))
            {
                SRID = 4326
            },
            Name = $"CompanyPlace_{id}",           
            Type = (TypeCompanyPlace)random,
            IsMain = id == 5,
            Area = randArea,
            CompanyId = randCompany
        };
        // описание
        companyPlace.Description = $"{TypeName[companyPlace.Type] ?? ""}-{id}";

        // возвращаем обьект
        return companyPlace;
    } // CompanyPlace

    // генерация точек
    public static IEnumerable<CompanyPlace> CompanyPlaces(int ids)
         => Enumerable.Range(1, ids + 1)
           .Select(CompanyPlace);

  
    // генерация точек в пределе
    public static Place RandPointLim(Point low,Point high)
    {
         double x = low.X + Random.Shared.NextDouble()
               * (high.X - low.X);
         double y = low.Y + Random.Shared.NextDouble()
                * (high.Y  - low.Y);
        return new(x, y); 
    } // RandPointLim
} // ImplementCompanyPlaces

