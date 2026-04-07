using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Dtoes.Analysis;
using GeoAnalytics.Models.Dtoes.DtoFront;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Enums;
using NetTopologySuite.Geometries;
using NetTopologySuite.Noding;
using System.Threading.Tasks;

namespace GeoAnalytics.Models.Other;
public static class ActionEntity
{
    // метод для обновления или добавление обьекта с личными данными
    public static Models.Entities.People People(Models.Dtoes.DtoFront.People people) =>
         new()
         {
             Id = people.Id,
             Surname = people.Surname,
             Name = people.Name,
             Patronymic = people.Patronymic,
             Passport = people.Passport,
             PhoneNumber = people.Number,
             Path = people.Path
         };

   
    // добавление изменение сущности вида деятельности компании
    public static KindActivityCompany KindActivityCompany(Models.Dtoes.Form.KindActivityCompany kind) =>
             new()
             {
                 Id = kind.Id,
                 KindActivity =  kind.KindActivity,
                 Type = (TypeKindActivity)kind.Type
             };
   
    // конвертирование из точек в улицы
    public static async Task<string> ConvertFromCoordinateToStreet(Point? coordinate, IMapService service)
            => coordinate != null 
           ? await service.GeoCodeStreetAsync(coordinate.X, coordinate.Y) : "";


    // добавление всех адресов
    // для генерации  

    public static async System.Threading.Tasks.Task AddAddressesAsync(List<Models.Entities.CompanyPlace>
        companyPlaces, IEntityRepository context, IMapService service)
    {

        // список адресов
        var addresses = await context.GetAllEntitiesAsync<Models.Entities.Address>();

        // точки
        var points = companyPlaces.Select(e => e.Point);

        // нужно смотреть по точке если нет добавлять
        foreach(var item in points)
        {
            // поиск точки
            var find = addresses.Find(e => e.Point == item);

            // проверка если не нулл
            if (find != null) continue;

            // если точки нет
            if(find is null)
            {
                await context.AddEntityAsync(new Entities.Address()
                {
                    Point = item,
                    Placement = await service.GeoCodeStreetAsync(item.X,item.Y)
                });
            } // if 
        } // foreach   

      
    } // AddAddressesAsync

    // ф-н для определения центра полигона
    public static Point DefineCenter(List<CompanyPlace> places)
    {
        // координаты для определения центра полигона
        var coords = places
            .Select(e => new Coordinate(e.Point.X, e.Point.Y))
            .ToList();
        // круг произвести замыкание и получить полигон
        coords.Add(coords[0]);
        var polygon = new Polygon(new
            LinearRing([.. coords]));
        // центр
        return polygon.Centroid;
    } // DefineCenter

    // функция для расчета
    public static Point Center(List<CompanyPlace> places, 
                               List<CompanyPlace> def)
     => places.Count >= 3 ? DefineCenter(places) 
        : DefineCenter(def);


    // конвертирования точки 
    public static double PointType(TypeCompanyPlace type)
    {
        if (type == TypeCompanyPlace.Warehouse) return 0.2;
        if (type == TypeCompanyPlace.Store) return 0.6;
        if (type == TypeCompanyPlace.Office) return 0.3;
        if (type == TypeCompanyPlace.Factory) return 0.5;
        return 0d;
    } // PointType

    public static string FindAddress(Point point, List<Models.Entities.Address> addresses)
    {
        var find = addresses.Find(e => e.Point == point);
        return find != null ? find.Placement : "";
    } // FindAddress


    // добавление сущности места для DRY 
    public static CompanyPlace CompanyPlace(Models.Dtoes.Form.CompanyPlace place)
        => new ()
        {
            Id = place.Id,
            Name = place.Name,
            Description = place.Description,
            IsMain = place.IsMain,
            Point = new(place.X,place.Y),
            Area = place.Area,
            Type = (TypeCompanyPlace)place.Type,
            CompanyId = place.CompanyId
        };

} // ActionEntity

