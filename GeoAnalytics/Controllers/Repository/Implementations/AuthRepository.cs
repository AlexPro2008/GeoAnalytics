using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service;
using GeoAnalytics.Models.Dtoes.Form;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.JWT;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static GeoAnalytics.Models.JWT.AuthOptions;

namespace GeoAnalytics.Controllers.Repository.Implementing;
// Реализация репозитория для аутентификации
// регистрация сервиса в Program.cs
public class AuthRepository(IEntityRepository context, TokenService tokenService) : IAuthRepository
{
    
    // аутенфикацию
    public async Task<string> AuthIdAsync(int id)
    {
        // ид
        var find = await context.GetEntityIdAsync<Models.Entities.Account>(e => e.Id == id);

      string jwtToken = find != null ? 
             tokenService
            .CreateToken(find.Username,find.Status,find.Id)
                                    :  "";
        return jwtToken;
    } // AuthIdAsync

    // Метод для аутентификации пользователя
    public async Task<int> AuthAccountAsync(string first, string password, int res)
    {
        
        int result;
        if (res == 0)
        {
            // Логика аутентификации пользователя
            // тут проверка без соли учитывается
            var account = await context.GetEntityIdAsync<Models.Entities.Account>
                (a => a.Username == first &&
               BCrypt.Net.BCrypt.Verify(password, a.Password));
            result = account != null ?
                             account.Id : 0;                                                            
        }
        else
        {
            var account = await context.GetEntityIdAsync<Models.Entities.Account>
                   (e => e.Email == first && BCrypt.Net.BCrypt.Verify(password, e.Password));
            result = account != null
                     ? account.Id
                     : 0;              
        } // if

        // Возвращаем найденный аккаунт или null, если не найден
        return result;
    } // AuthAccountAsync

    // метод для регистрации пользователя
    // mode - 0 - регистрация по логину, 1 - регистрация по почте
    public async System.Threading.Tasks.Task RegisterAccountAsync(Registration reg)
    {
        // создаем обьект
        var people = new Models.Entities.People()
        {
            Id = 0,
            Surname = reg.People.Surname,
            Name = reg.People.Name,
            Patronymic = reg.People.Patronymic,
            Gender = (Gender)reg.People.Gender,
            Path = reg.People.Path,
            Passport = reg.People.Passport,
            PhoneNumber = reg.People.Number
        };

        // добавили предпринимателя
        await context.AddEntityAsync(people);

        // хеширование пароля
        string hashed = BCrypt.Net.BCrypt
            .HashPassword(reg.Account.Password);

        // добавляем аккаунт
        var account = new Models.Entities.Account()
        {
            Id = 0,
            PeopleId = people.Id,
            Username = reg.Account.Username,
            Password = hashed,
            Status = Status.Enterpriser,
            Email = reg.Account.Email
        };

        // добавляем
        await context.AddEntityAsync(account);
    } // RegisterAccountAsync


    // метод проверяет данные и потом получает 
    // авторизированный 
    public async System.Threading.Tasks.Task<Models.Entities.Account> CheckDataAsync(string login, string password)
    {
        // данные
        var data = await context.GetAllEntitiesAsync<Models.Entities.Account>();
        // проверка
        var find = data.Find(e => e.Username == login && BCrypt.Net.BCrypt.Verify(password, e.Password));
        return find!;
    } // CheckDataAsync

} // AuthRepository

