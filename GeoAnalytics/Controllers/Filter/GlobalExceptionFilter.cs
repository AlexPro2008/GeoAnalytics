using GeoAnalytics.Models.Valid;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;


namespace GeoAnalytics.Controllers.Filter;


// Глобальный фильтр для обработки исключений 
public class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) : IExceptionFilter
{
    
    // для обработки исключения мы немного переопредели логику
    public void OnException(ExceptionContext context)
    {
        // логируем на сервере
        logger.LogError(context.Exception,ValidMessage.ErrorFilter);

        // создаем ссылку обьект для результата на анонимный обьект
        var result = new ObjectResult(new
        {
            message = ValidMessage.ErrorFilter,
            timestamp = $"{DateTime.UtcNow:HH:mm:ss}"
        })
        {
            StatusCode = 500
        };

        // установили ссылки
        context.Result = result;
        context.ExceptionHandled = true;
    }  // OnException
} // GlobalExceptionFilter

