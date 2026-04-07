using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Models.Dtoes.DtoFront;
using GeoAnalytics.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace GeoAnalytics.Controllers;

[Route("api/[controller]")]
[ApiController]
// Контроллер аккаунтов 
// Изменение Удаление и так далее
public class AccountController(IEntityRepository context) : ControllerBase
{
    // список аккаунтов
    [HttpGet("get-all-account")]
    [Authorize]
    public async Task<IActionResult> AccountsAsync()
    {
        var accounts = await context.GetAllEntitiesAsync<Models.Entities.Account>();
        return Ok(accounts);
    } // AccountsAsync

    // изменение аккаунта
    [HttpPost("change-account")]
    [Authorize]
    public async Task<IActionResult> ChangeAccountAsync([FromBody] Models.Dtoes.Form.Account account)
    {
        // изменение аккаунта
        var find = await context.GetEntityIdAsync<Models.Entities.Account>(e => e.Username == account.Username);
        var accountProxy = new Models.Entities.Account()
        {
             Id = find.Id,
             Username = account.Username,
             Password = account.Password,
             Email = account.Email,
             PeopleId = find.PeopleId,
        };
        await context.UpdateEntityAsync(accountProxy);
        return Ok();
    } // ChangeAccountAsync

    // удаление аккаунта
    [HttpDelete("remove-account/{id}")]
    [Authorize]
    public async Task<IActionResult> RemoveAccountAsync(int id)
    {
        var state = await context.DeleteEntityAsync<Models.Entities.Account>(id);
        return Ok(state);
    } // RemoveAccountAsync

} // AccountController
