using GeoAnalytics.Models.Dtoes.Form;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.JWT;
using Microsoft.AspNetCore.Mvc;

namespace GeoAnalytics.Controllers.Repository.Contracts;

 public interface IAuthRepository
{
    // Метод для аутентификации пользователя
    public Task<int> AuthAccountAsync(string login, string password,int res);

    // Формирования JWT благодаря id
    public Task<string> AuthIdAsync(int id);

    // метод для регистрации пользователя
    public System.Threading.Tasks.Task RegisterAccountAsync(Registration reg);

    // метод проверяет данные и потом получает 
    // авторизированный 
    public System.Threading.Tasks.Task<Models.Entities.Account> CheckDataAsync(string login, string password);

} // IAuthRepository

