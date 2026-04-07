using GeoAnalytics.Controllers.Repository.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeoAnalytics.Controllers;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TaskController
    (IEntityRepository context)
    : ControllerBase
{
    // просмотр всех задач
    [HttpGet("get-all-task-by-id/{id}")]
    public async Task<IActionResult>  TasksAsync(int id)
    {
        // получаем данные
        var find = await context.GetEntityIdAsync<Models.Entities.People>
                         (e => e.Id == id);

        // если не найдено возвращаем пустоту
        if (find is null) return Ok();

        // возвращаем с проекцией
        var result = find.Tasks
                        .Select(e => new
                        {
                            e.Id,
                            e.Target,
                            e.Title,
                            e.Description
                        });
        return Ok(result);
    } // TasksAsync

    // проверка данных
    [HttpGet("get-cur-task/{id}")]
    public async Task<IActionResult> CurTaskAsync(int id)
    {
        // поиск 
        var find = await context.GetEntityIdAsync<Models.Entities.Task>
                   (e => e.Id == id);
        if(find is null) return Ok(new Models.Dtoes.Form.Task(0,"","","",0));
        return Ok(new Models.Dtoes.Form.Task(
            find.Id,find.Title,find.Target,find.Description,find.PeopleId))
            ; 
    } // CurTaskAsync

    // добавление задачи
    [HttpPost("add-task")]
    public async Task<IActionResult> AddTaskAsync([FromBody] Models.Dtoes.Form.Task data)
    {
        // добавляем
        var task = new Models.Entities.Task()
        {
             Description = data.Description,
             Title = data.Title,
             Target = data.Target,
             PeopleId = data.PeopleId,
             CreatedAt = DateTime.UtcNow,
        };

        // добавляем 
        await context.AddEntityAsync(task);
        return Ok();
    } // AddTaskAsync

    // обновление
    [HttpPut("update-task")]
    public async Task<IActionResult> UpdateTaskAsync([FromBody] Models.Dtoes.Form.Task data)
    {
        // обновляем
        var task = new Models.Entities.Task()
        {
            Id = data.Id,
            Title = data.Title,
            Target = data.Target,
            Description = data.Description, 
            PeopleId = data.PeopleId,
            UpdatedAt = DateTime.UtcNow,
        };
        // проводим
        await context.UpdateEntityAsync(task);
        return Ok();
    } // UpdateTaskAsync

    // удаление 
    [HttpDelete("remove-task-by-id/{id}")]
    public async Task<IActionResult> RemoveTaskAsync(int id)
    {
        var res =  await context
            .DeleteEntityAsync<Models.Entities.Task>(id);
        return Ok(res);
    } // RemoveTaskAsync
} // TaskController

