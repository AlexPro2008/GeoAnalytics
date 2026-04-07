using GeoAnalytics.Models.Valid;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeoAnalytics.Controllers;
[Route("api/[controller]")]
[ApiController]
// Контроллер для обработки фотографии
public class PhotoController : ControllerBase
{
    // загрузка файла
    // добавление фотографии
    [HttpPost("add-photo")]
    public async Task<IActionResult> AddPhotoAsync([FromForm] IFormFile file)
    {
        // валидность
        if (file == null || file.Length == 0) return BadRequest($"{file} + {ValidMessage.ErrorNotData}");
        // путь файла куда будем сохранять
        var filePath = Path.Combine("wwwroot", "images", file.FileName);
        // сохранение файла
        await using var thread = new FileStream(filePath, FileMode.Create);
        // копируем исходный поток байт в поток файла
        await file.CopyToAsync(thread);
        // возвращаем JSON 
        return new JsonResult(new { fileName = $"Файл - {file.FileName} успешно загружен" });
    } // AddPhotoAsync
} // PhotoController
