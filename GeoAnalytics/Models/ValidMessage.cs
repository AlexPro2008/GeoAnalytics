using GeoAnalytics.Models.SoftDeletes;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GeoAnalytics.Models.Valid;
// статический класс для отправки ошибки со стороны клиента
public static class ValidMessage
{
    // для отправки ошибки
    public static readonly string ErrorFilter = "Произошла ошибка со стороны сервера , пожалуйста повторите действие заново";

    // обще принятое написание 
    public static readonly string ErrorNotData = "Не валидные данные или их нет";

    // для не найденного элемента
    public static readonly string ErrorNotFound = "Элемент не найден";
        
} // Valid

