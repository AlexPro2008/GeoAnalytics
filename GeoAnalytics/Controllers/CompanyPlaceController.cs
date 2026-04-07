using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Dtoes.DtoFront;
using GeoAnalytics.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Claims;
using static GeoAnalytics.Models.Other.ActionEntity;

namespace GeoAnalytics.Controllers;
[Authorize]
[Route("api/[controller]")]
[ApiController]
// Контроллер отвечает за поиск добавление удаление и обновление гео точки компании
public class CompanyPlaceController(
    IEntityRepository context,
    IMapService service) : ControllerBase
{
    // служба для возвращения адреса
    // здесь спорно вроде и GET но если координатов
    // таких нет то мы их получаем от стороннего сервиса и сохраняем в БД
    [HttpPost("get-address-analysis")]
    public async Task<IActionResult> AddressAsync([FromBody] double[] coords)
    {
        // базовый параметр 
        var address = string.Empty;
        // используем прямую провайдер чтобы он использовать
        // GIST индекс для поиска по координатам
        // обеспечивая логарифмическую сложность поиска
        var addressesDB = context.GetAllProvider<Models.Entities.Address>();
        var point = new Point(coords[0], coords[1]);
        var find = await addressesDB.FirstOrDefaultAsync(e => e.Point == point);
                              
        // поиск в БД по координатам
        if (find is null)
        {
            address = await service.GeoCodeStreetAsync(coords[0], coords[1]);
        }
        else
        {
            address = find.Placement;
        } // if

        return Ok(address);
    } // AddressAsync

    // список гео точек иных компаний
    [HttpGet("get-other-company-places/{id}")]
    public async Task<IActionResult> OtherCompanyPlacesAsync(int id)
    {
        // точки 
        var places = context.GetAllProvider<Models.Entities.CompanyPlace>();
        var addresses = await context.GetAllEntitiesAsync<Models.Entities.Address>();
        // фильтруем
        var filter = places
            .Where(e => e.Company.PeopleId != id).ToList();

        // добавление адресов
        await AddAddressesAsync(filter, context, service);

        // возвращаем
        return Ok(filter
          .Select(e => new
          {
              e.Id,
              e.Name,
              e.Description,
              Placement = FindAddress(e.Point, addresses),
              e.IsMain,
              e.Point.X,
              e.Point.Y,
              CompanyName = e.Company.Name,
              e.Company.KindActivity.KindActivity,
              e.CompanyId
          }));
    } // OtherCompanyPlacesAsync

    // список гео точек благодаря ид предпринимателя
    [HttpGet("get-company-places-by-enterpriser/{id}")]
    public async Task<IActionResult> CompanyPlacesEnterpriserAsync(int id)
    {
        // производим поиск
        var companyPlaces = await context
            .GetAllEntitiesAsync<Models.Entities.CompanyPlace>();
        // другие точки предприятий для отображения
        var otherCompanyPlaces = await context.GetAllEntitiesAsync<Models.Entities.CompanyPlace>();
        var filter = otherCompanyPlaces.Where(e => e.Company.PeopleId != id);
        // поиск точек принадлежащий предпринимателю
        var places = companyPlaces.Where(e => e.Company.PeopleId == id).ToList();
        // указатель на точку
        var center = Center(places, companyPlaces);
        // если есть
        var isAny = places.Any();
        var address = await context.GetAllEntitiesAsync<Models.Entities.Address>();
        // если нет точек то данное ветвление не действует
        if (isAny)
        {
            // добавление мест 
            await AddAddressesAsync(places, context, service);
        } // if 


        // возвращаем ответ
        return Ok(new
        {
            places = places.Select(
               e => new Models.Dtoes.Result
               .CompanyPlace(e.Id,
               e.Point.X,
               e.Point.Y, e.Type, e.Name,
               e.Description, e.IsMain,
               e.Company.Name,
               e.CompanyId, FindAddress(e.Point, address), e.Area)),

            Center =
            new { center.X, center.Y }
        });
    } // CompanyPlacesEnterpriserAsync

    // получение заданной точки
    [HttpGet("get-company-place-by-id/{id}")]
    public async Task<IActionResult> CompanyPlaceAsync(int id)
    {
        // получаем из claim 
        var peopleId = int.Parse(User
            .FindFirstValue("userId")!);
        // производим поиск
        var companyPlace = await context.GetEntityIdAsync
            <Models.Entities.CompanyPlace>(e => e.Id == id);
        
        var addresses = await context.GetAllEntitiesAsync<Models.Entities.Address>();
        if (companyPlace == null)
        {
            // в случае если точка не найдена возвращаем дефолтный объект
            var companies = await context.GetAllEntitiesAsync<Models.Entities.Company>();
            var firstOr = companies
                .FirstOrDefault(e => e.PeopleId == peopleId)?.Id;
            var def = new Models.Dtoes.Form
                .CompanyPlace(0, "", "", false, 0, 0, 10, 1,firstOr ?? 0, "");
            return Ok(def);

        } // if 

        // проверка принадлежит запрос предпринимателя к заданной точке
        if (companyPlace.Company.PeopleId != peopleId
            && !User.IsInRole("Admin")) return Forbid();

        return Ok(new
        {
            companyPlace.Id,
            companyPlace.Point.X,
            companyPlace.Point.Y,
            companyPlace.IsMain,
            companyPlace.Name,
            companyPlace.Description,
            companyPlace.Area,
            companyPlace.Type,
            Placement = FindAddress(companyPlace.Point,
            addresses),
            companyPlace.CompanyId
        });
    } // CompanyPlaceAsync


    // добавление новой гео-точки предприятия благодаря адресу
    [HttpPost("add-company-place-by-placement")]
    public async Task<IActionResult> AddCompanyPlaceAsync(
          [FromBody] Models.Dtoes.Form
          .CompanyPlace companyPlaceDto)
    {
        
        // конвертируем
        var convert = await service
            .GeoCodeAsync(companyPlaceDto.Placement);
        var point = new Point(convert.Item2,
            convert.Item1);

        // формируем сущность для добавления
        var proxy = CompanyPlace(companyPlaceDto);
        proxy.Point = point;

        // добавление гео-точки
        // при рассмотрение координатов
        // они будут преобразованы в нужный формат
        await context.AddEntityAsync(proxy);


        // возврат ок при не возникновении ошибок
        return Ok();
    } // AddGeoPointAsync

    // добавление новой гео-точки предприятия благодаря координатам
    [HttpPost("add-company-place-by-coords")]
    public async Task<IActionResult> AddCompanyPlaceByCoordsAsync(
        [FromBody] Models.Dtoes.Form.CompanyPlace companyPlaceDto)
    {
        
        // добавление гео-точки
        await context.AddEntityAsync(CompanyPlace(companyPlaceDto));
        // возврат ок при не возникновении ошибок
        return Ok();
    } // AddCompanyPlaceByCoordsAsync


    // изменение информации о гео-точке предприятия
    // при рассмотрение со стороны адреса
    [HttpPut("update-company-place-by-placement")]
    public async Task<IActionResult> UpdateCompanyPlaceAsync(
        [FromBody] Models.Dtoes
                         .Form.CompanyPlace companyPlaceDto)
    {

        // конвертируем
        var convert = await service.GeoCodeAsync(companyPlaceDto.Placement);
        var point = new Point(convert.Item2, convert.Item1);

        // формируем сущность для обновления
        var proxy = CompanyPlace(companyPlaceDto);
        proxy.Point = point;

        // обновление гео-точки
        await context.UpdateEntityAsync(proxy);
        // возврат ок при не возникновении ошибок
        return Ok();
    } // UpdateCompanyPlaceAsync

    // обновление по координатам
    [HttpPut("update-company-place-by-coords")]
    public async Task<IActionResult> UpdateCompanyPlaceByCoordsAsync(
        [FromBody] Models.Dtoes.Form.CompanyPlace place)
    {
        var proxy = CompanyPlace(place);
        // обновляем
        await context.UpdateEntityAsync(proxy);
        // возврат ок при не возникновении ошибок
        return Ok();
    } // UpdateCompanyPlaceByCoordsAsync

    // короткое обновление по координатам
    [HttpPut("short-update-company-place-by-coords")]
    public async Task<IActionResult> ShortUpdateCompanyPlaceByCoordsAsync(
        [FromBody] Models.Dtoes.Form.IdPlace place)
    {
        var proxy = await context.GetEntityIdAsync<Models.Entities.CompanyPlace>(e => e.Id == place.Id);
        proxy.Point = new Point(place.Coords[0], place.Coords[1]);
        // обновляем
        await context.UpdateEntityAsync(proxy);
        // возврат ок при не возникновении ошибок
        return Ok();
    } // ShortUpdateCompanyPlaceByCoordsAsync

    // удаление гео-точки предприятия по ид
    [HttpDelete("delete-company-place/{id}")]
    public async Task<IActionResult> DeleteCompanyPlaceAsync([FromRoute] int id)
    {
        // удаление гео-точки
        var result = await context.DeleteEntityAsync<Models.Entities.CompanyPlace>(id);
        // возврат результата
        IActionResult res = result ?
              Ok()
              :
              NotFound();
        return res;
    } // DeleteCompanyPlaceAsync



} // CompanyPlaceController

