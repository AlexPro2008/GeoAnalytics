using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoAnalytics.Controllers;
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class AdminController(IEntityRepository context,IEmailService email) 
                  : ControllerBase
{
    // отображения всех сообщений
    [HttpGet("get-all-support")]
    public async Task<IActionResult> SupportsAsync()
    {
        // отображаем все сообщения
        var supports = await context
            .GetAllEntitiesAsync<Models.Entities
            .Support>();
        var res = supports
            .Select(e => new
        {
             e.Id,
             e.Email,
             e.Theme,
             e.Description,
             e.Status,
             e.CreatedAt
        });
        return Ok(res);
    } // SupportAsync

    // отображения пользователей
    [HttpGet("get-all-users")]
    public async Task<IActionResult> UsersAsync()
    {
        // отображаем 
        var users = await context.GetAllEntitiesAsync<Models.Entities.Account>();
        // меняем на просмотрено
        var provider = context.GetAllProvider<Models.Entities.Support>();
        // получаем множество
        var messagesNonVisit = provider.Where(e => e.Status == Models.Enums.StatusResult.New);
        // обновляем то что новое
        await messagesNonVisit
              .ExecuteUpdateAsync(e => e
              .SetProperty(e => e.Status, 
              Models.Enums.StatusResult.Looked));

        // отправляем на почту к клиенту для оповещения что письмо просмотрено
        foreach(var item in messagesNonVisit)
        {
            // отправляем на почту
            await email.SendAsync(item.Email,
                "Статус вашего сообщения", 
                "Ваше сообщение было просмотрено нашим администратором и скоро будет обработано.");
        }

        // проекция
        var result = users.Select(e => new
        {
              e.Id,
              e.Email,
              e.Status,
              e.Username,
              e.People.Surname,
              e.People.Name,
              e.People.Patronymic,
              Companies = e.People.Companies
              .Select(e => new {e.Name,e.KindActivity.KindActivity}),
              e.CreatedAt,
              e.UpdatedAt,
              e.DeletedAt,
              e.IsDeleted,
              
        });
        return Ok(result);
    } // UsersAsync
} // AdminController

