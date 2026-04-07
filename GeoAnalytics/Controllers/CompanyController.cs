using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Dtoes.DtoFront;
using GeoAnalytics.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using static GeoAnalytics.Models.Other.ActionEntity;

namespace GeoAnalytics.Controllers;

// контроллер компании
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CompanyController(IEntityRepository context, IMapService service) : ControllerBase
{
    // получить текущее компанию к форме
    [HttpGet("get-company-by-id/{id}")]
    public async Task<IActionResult> CurCompanyAsync(int id)
    {
        var company = await context.GetEntityIdAsync<Models.Entities.Company>
                   (e => e.Id == id);
        if (company is null) return Ok(new Models.Dtoes
            .Form.Company(0, "", "", 1, 0)); ;
        return Ok(new Models.Dtoes.Form.Company(company.Id, company.Name, company.Description, company.KindActivityId, company.PeopleId));
    } // CurCompanyAsync

    // получение в default всех компаний
    [HttpGet("get-all-default-by-id/{id}")]
    public async Task<IActionResult> CompaniesDefaultAsync(int id)
    {
        var people = await context.GetEntityIdAsync<Models.Entities.People>(e => e.Id == id);
        return Ok(people?.Companies
             .Select(e => new
             {
                 e?.Id,
                 e?.Name
             }));
    } // CompaniesDefaultAsync 

    // получение всех компаний без точек
    [HttpGet("get-all-company-by-id/{id}")]
    public async Task<IActionResult> CompaniesAsync(int id)
    {
        var people = await context.GetEntityIdAsync<Models.Entities.People>(e => e.Id == id);
        var addresses = await context.GetAllEntitiesAsync<Models.Entities.Address>();
        if (people is null) return NotFound();
        var result = people.Companies.Select(e =>
        {
            // точки
            var geoCompanyPlace = e.CompanyPlaces;
            // проверка
            var main = 
               e.CompanyPlaces.FirstOrDefault(e => e.IsMain); 
            // полное имя
            var fullname = $"{e.People.Surname} {e.People.Name[0]}.{e.People.Patronymic[0]}.";
            return new
            {
                e.Id,
                e.Name,
                e.Description,
                e.KindActivityId,
                e.KindActivity.KindActivity,
                fullname,
                Placement = main != null 
                ?
                FindAddress(main!.Point,addresses) : "",
                e.CompanyPlaces?.Count
            };
        });
        return Ok(result);
    } // CompaniesAsync

    // Получение всех компаний с точками
    [HttpGet("get-all-company-places-by-id/{id}")]
    public async Task<IActionResult> CompaniesPlacesAsync(int id)
    {

        // получение всех компании
        var people = await context.GetEntityIdAsync<Models.Entities.People>(e => e.Id == id);
        if (people == null) return NotFound();
        return Ok(people.Companies.Select(e =>
        {
            // множество гео-точек
            var companyPlaces = e.CompanyPlaces
                   .Select(async e =>
                   {
                       var street = await ConvertFromCoordinateToStreet(e.Point, service);
                       return new
                       {
                           e.Id,
                           street,
                           e.Point.X,
                           e.Point.Y,
                           e.Description,
                           e.Type,
                           e.Area
                       };
                   });

                   // ФИО
                   var fullName = $"{e.People.Surname} {e.People.Name[0]}.{e.People.Patronymic[0]}.";
                   return new
                   {
                       e.Id,
                       e.Name,
                       e.Description,
                       e.KindActivityId,
                       fullName,
                       CompanyPlaces = companyPlaces.Select(e => e.Result)
                   };

               }));
    } // CompaniesAsync


    // Добавление
    [HttpPost("add-company")]
    public async Task<IActionResult> AddCompanyAsync([FromBody]
    Models.Dtoes.Form.Company companyDto)
    {
        // создали обьект
        var company = new Models.Entities.Company
        {
            KindActivityId = companyDto.KindActivityId,
            Name = companyDto.Name,
            Description = companyDto.Description,
            PeopleId = companyDto.PeopleId
        };
        // добавление компании
        await context.AddEntityAsync(company);
        // возврат ок при не возникновении ошибок
        return Ok();
    } // AddCompanyAsync

    // Изменение
    [HttpPut("update-company")]
    public async Task<IActionResult> UpdateCompanyAsync([FromBody] Models.Dtoes.Form.Company companyDto)
    {
        // компания 
        var company = new Models.Entities.Company()
        {
            Id = companyDto.Id,
            KindActivityId = companyDto.KindActivityId,
            Description = companyDto.Description,
            Name = companyDto.Name,
            PeopleId = companyDto.PeopleId
        };
        // обновление компании
        await context.UpdateEntityAsync(company);
        // возврат ок при не возникновении ошибок
        return Ok();
    } // UpdateCompanyAsync

    // Удаление
    [HttpDelete("remove-company-by-id/{id}")]
    public async Task<IActionResult> DeleteCompanyAsync([FromRoute] int id)
    {
        // удаление компании
        var result = await context.DeleteEntityAsync<Models.Entities.Company>(id);
        // возврат результата
        if (result)
            return Ok();
        else
            return NotFound();
    } // DeleteCompanyAsync
} // CompanyController 