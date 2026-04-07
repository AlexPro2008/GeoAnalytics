using GeoAnalytics.Models.Valid;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;
namespace GeoAnalytics.Controllers.Filter;

// Глобальный фильтр для обработки исключений 
public class GlobalValidationExceptionFilter : ActionFilterAttribute
{

    // для обработки исключения мы немного переопредели логику
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            // ссылка на список ошибок
            var errors = context.ModelState
                .Values.SelectMany(s => s.Errors)
                       .Select(s => s.ErrorMessage).ToList();

            context.Result = new BadRequestObjectResult(new
            {
                data = "Валидация со стороны сервера не подтверждена",
                errors
            });
           
        } // if
    } // OnActionExecuting
} // GlobalValidationExceptionFilter

