using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Enums;
using Microsoft.AspNetCore.Mvc;
namespace GeoAnalytics.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SupportController(
     IEntityRepository context,
     IEmailService service) : ControllerBase 
{
   

    // создания поддержки
    [HttpPost("add-support")]
    public async Task<IActionResult> CreateSupportAsync([FromBody] Models.Dtoes.Form.Support support)
    {
        // собрали обьект
        var proxy = new Models.Entities.Support()
        {
             Email = support.Email,
             Theme = support.Theme,
             Description = support.Description,
             Status = (StatusResult)support.StatusResult,
        };
        // добавляем
        await context.AddEntityAsync(proxy);
        return Ok();
    } // CreateSupportAsync 

    // формирование ответа 
    [HttpPut("response")]
    public async Task<IActionResult> UpdateSupportAsync([FromBody] Models.Dtoes.Form.Response support)
    {
        // поиск
        var find = await context.GetEntityIdAsync<Models.Entities.Support>
               (e => e.Id == support.Id);

        // изменяем
        find.Response = support.Description;
        find.Status = (StatusResult)support.Status;
        // проверка что результат принят и пояснения есть
        if(find.Status == StatusResult.Accept && find
            .Response!.Trim() != "")
        {
            // служба отправляет ответ
            await service.SendAsync(find.Email,
                find.Theme,"Ответ от администратора "+ find.Response!);
        } // if 

        // отмена причины
        if(find.Status == StatusResult.Reject &&
            find!.Response!.Trim() != "")
        {
            // служба отправляет ответ
            await service.SendAsync(find.Email,
                find.Theme,"Ответ от администратора: " + find.Response!);
        } // if

        // обновляем
        await context.UpdateEntityAsync(find);
        return Ok();
    } // UpdateSupportAsync   

} // SupportController

