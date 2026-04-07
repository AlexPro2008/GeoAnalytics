using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Mozilla;
using static GeoAnalytics.Models.Other.ActionEntity;

namespace GeoAnalytics.Controllers;

[Route("api/[controller]")]
[ApiController]

// Контроллер Вида деятельности и людей и предприятий
public class KindActivityController(IEntityRepository context) : ControllerBase
{
    // Список всех видов деятельностей предприятий
    [Authorize]
    [HttpGet("get-kind-activities-for-companies")]
    public async Task<IActionResult> KindActivitiesCompaniesAsync()
    {
        var kindActivities = await context.GetAllEntitiesAsync<KindActivityCompany>();
        return Ok(kindActivities.Select(e => new
        {
            e.Id,
            e.KindActivity,
            e.Type
        }));
    } // KindActivitiesCompaniesAsync


    // вид деятельности у компании
    [Authorize]
    [HttpGet("get-kind-activity-cur-company/{companyId}")]
    public async Task<IActionResult> KindActivityCurCompany(int companyId)
    {
        // получаем предприятие
        var company = await context.GetEntityIdAsync<Company>(e => e.Id == companyId);
        return Ok(company.KindActivity);
    } // KindActivityCurCompany

    // заданный вид деятельности
    [Authorize(Roles = "Admin")]
    [HttpGet("get-cur-kind-activity-by-id/{id}")]
    public async Task<IActionResult> KindActivityByIdAsync(int id)
    {
        var kind = await  context.GetEntityIdAsync<KindActivityCompany>(e => e.Id == id);
        if (kind is null) return Ok(new
        {
             Id = 0,
             KindActivity = "",
             Type = TypeKindActivity.A
        });
        return Ok(new
        {
            kind.Id,
            kind.KindActivity,
            kind.Type
        });
    } // KindActivityByIdAsync


    [Authorize(Roles = "Admin")]
    // Добавление вида деятельности по компаниям
    [HttpPost("add-kind-activity")]
    public async Task<IActionResult> AddKindActivityCompanyAsync([FromBody] Models.Dtoes.Form.KindActivityCompany frontActivity)
    {
        // добавляем       
        await context.AddEntityAsync(KindActivityCompany(frontActivity));
        return Ok();
    } // AddKindActivityCompanyAsync

    
    [Authorize(Roles = "Admin")]
    // Изменение вида деятельности компании
    [HttpPut("update-kind-activity")]
    public async Task<IActionResult> UpdateKindActivityCompanyAsync([FromBody] Models.Dtoes.Form.KindActivityCompany front)
    {
         // изменяем
         await context.UpdateEntityAsync(KindActivityCompany(front));   
         return Ok();
    } // UpdateKindActivityCompanyAsync


    [Authorize(Roles = "Admin")]
    // удаление вида деятельности компании
    [HttpDelete("remove-kind-activity/{id}")]
    public async Task<IActionResult> RemoveKindActivityCompanyAsync(int id)
    {
         var state = await context.DeleteEntityAsync<KindActivityCompany>(id);
         return Ok(state);
    } // RemoveKindActivityCompanyAsync

    
} // KindActivityController

