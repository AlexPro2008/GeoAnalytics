using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models;
using GeoAnalytics.Models.Dtoes.Form;
using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Valid;
using MailKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Pkcs;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text.RegularExpressions;
namespace GeoAnalytics.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthRepository auth,
    IEntityRepository context, IEmailService service) : ControllerBase
{

    // проверка логина и пароля
    [HttpGet("login/{username}-{password}")]
    public async Task<IActionResult> LoginAsync(string username, string password)
    {
      
        // принимает параметры
        int find;

        // проверка то есть почта
        if (username.Contains('@'))
        {

            // поиск аккаунта
            find = await auth.AuthAccountAsync(username, password, 1);
        }
        else
        {
            find = await auth.AuthAccountAsync(username, password, 0);
        } // if

        // если не найден
        if (find == 0) return Unauthorized();

        // аккаунт найден
        var account = await context.GetEntityIdAsync<Models.Entities.Account>(e => e.Id == find);

        // формируем код
        var code = new Models.Entities.VerificationCode()
        {
            AccountId = account.Id,
            CreatedAt = DateTime.Now,
            ExpiredAt = DateTime.Now.AddMinutes(5),
            Code = Random.Shared.Next(111_111, 999_999)
        };


         // создали
         await context.AddEntityAsync(code);
        // отправили
        await service.SendAsync(account.Email, 
            $"Подтверждение активно до {code.ExpiredAt:dd-MM-yyyy} {code.ExpiredAt:HH:mm:ss}",

            $"Подтверждение {code.Code}");

        // возвращаем аккаунт
        // отдача
        return Ok(find);
    } // LoginAsync
   

    // подтверждение кода и получение JWT
    [HttpGet("verify/{code}-{id}")]
    public async Task<IActionResult> VerifyAsync(int code, int id)
    {
        // поиск кода
        var verificationCodes = await context.GetAllEntitiesAsync<Models.Entities.VerificationCode>();
        var find = verificationCodes.LastOrDefault(e => e.AccountId == id);

        // если не найден
        if (find is not null)
        {
            // если найден проверяем совпадает ли код
            if (find.Code != code)
            {
                // если код не совпадает то уменьшаем количество попыток и обновляем код
                find.Attempts = --find.Attempts;
                await context.UpdateEntityAsync(find);
                // код проверка
                // оповещение пользователя о том что код не верный и сколько попыток осталось
                return Unauthorized(new 
                {message = "Код подтверждения не верный",attempts = find.Attempts });
            } // if

            // если количество попыток равно нулю то удаляем код и запрещаем выдавать JWT
            // если найден но количество попыток равно нулю то удаляем код и запрещаем выдавать JWT
            if (find.Attempts == 0)
            {
                await context.DeleteEntityAsync<Models.Entities.VerificationCode>(find.Id);
                return Unauthorized(new { message = "Количество попыток больше не осталось", attempts=find.Attempts });
            } // if

            // если найден проверяем не истек ли срок действия кода
            if (DateTime.Now > find!.ExpiredAt)
            {
                // если истек удаляем код и запрещаем выдавать JWT
                await context.DeleteEntityAsync<Models.Entities.VerificationCode>(find.Id);
                return Unauthorized(new { message = "Срок истек",attempts = find.Attempts });
            } // if
        } // if 

        var status = find!.Account.Status;
        // если код совпадает и количество попыток не равно нулю и срок действия кода не истек то выдаем JWT
        // если найден удаляем код
        await context.DeleteEntityAsync<Models.Entities.VerificationCode>(find!.Id);

        // выдаем JWT
        var jwt = await auth.AuthIdAsync(id);

        return Ok(new { jwt, status });
    } // VerifyAsync



    // данные отдает
    [Authorize]
    [HttpGet("get-user-data")]
    public async Task<IActionResult> DataAsync()
    {
        // поиск
        var find = await context.GetEntityIdAsync<Models.Entities.Account>
            (e => e.Id == int.Parse(User.FindFirstValue("userId")! ?? "0"));

        // если нет
        if (find is null) return Ok(0);
        return Ok(find.Id);
    } // DataAsync

    // регистрация нового пользователя
    [HttpPost("registration")]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] Registration reg)
    {
        // уникальность логина
        var account = await context.GetAllEntitiesAsync<Models.Entities.Account>();
        // проверка
        var checkUnique = account.FirstOrDefault(e => e.Username == reg.Account.Username);

        // если есть такое значит нет уникальности
        if (checkUnique is not null) return Unauthorized();

        // регистрация
        await auth.RegisterAccountAsync(reg);

        // возвращаем аккаунт
        return Ok();
    } // RegisterAsync


    // получение информации 
    [Authorize]
    [HttpGet("get-user-info/{id}")]
    public async Task<IActionResult> UserInfoAsync(int id)
    {
        // ид получаем от JWT
        var userId = int.Parse(User
            .FindFirst("userId")!.Value);

        if (userId != id && !User.IsInRole("Admin")) return Forbid();

        // получаем ид и ид запрашиваемого предпринимателем
        var account = await context
            .GetEntityIdAsync<Models.Entities.Account>
              (e => e.Id == id);

        // если данные не найдены
        if (account == null) return NotFound();

        // если есть данные возвращаем
        return Ok(new
        {
            account.Id,
            account.People.Surname,
            account.People.Name,
            account.People.Patronymic,
            Number = account.People.PhoneNumber,
            account.People.Passport,
            account.People.Path,
            account.People.Gender,
            account.Username,
            account.Email
        });
    } // UserInfoAsync

    // обновление данных пользователя
    [Authorize]
    [HttpPut("update-user")]
    public async Task<IActionResult> UpdateUserAsync([FromBody] Models.Dtoes.Form.Registration temp)
    {
        // поиск пароля
        var account = await context.GetEntityIdAsync<Models.Entities.Account>
            (e => e.Id == temp.People.Id);

        // поиск человека
        // пароль
        var password = account.Password;


        // собираем обьект
        var regProxy = new Models.Entities.People()
        {
            Id = temp.People.Id,
            Surname = temp.People.Surname,
            Name = temp.People.Name,
            Patronymic = temp.People.Patronymic,
            PhoneNumber = temp.People.Number,
            Gender = (Models.Enums.Gender)temp.People.Gender,
            Path = temp.People.Path,
            Passport = temp.People.Passport
        };

        // аккаунт               

        account.Username = temp.Account.Username;
        account.Password = temp.Account.Password.Length >= 8 ?
             BCrypt.Net.BCrypt
             .HashPassword(temp.Account.Password)
             : password;
        account.Email = temp.Account.Email;
        


        // обновляем
        await context.UpdateEntityAsync(regProxy);
        await context.UpdateEntityAsync(account);
        // оповещение об обновление профиля
        await service.SendAsync(account.Email,
           "Профиль","Ваш профиль обновился");


        // успешно отвечаем
        return Ok();
    } // UpdateUserAsync

    // Изменения пароля с заданной почтой
    [HttpGet("prepare-reset-password-cur-email/{email}")]
    public async Task<IActionResult> PrepareResetPasswordAsync(string email)
    {
        // поиск почты
        var accounts = await context.GetAllEntitiesAsync<Models.Entities.Account>();
        var account = accounts.Find(e => e.Email == email);

        // если не найдено
        if (account is null) return NotFound();

        // формируем код
        var code = new Models.Entities.VerificationCode()
        {
            AccountId = account.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiredAt = DateTime.UtcNow.AddMinutes(5),
            Code = Random.Shared.Next(111_111, 999_999)
        };

        // создали

        await context.AddEntityAsync(code);


        // если сеанс совпадает
        if (DateTime.Now == code.ExpiredAt)
        {
            await context.DeleteEntityAsync<Models.Entities.VerificationCode>(code.Id);
            return Forbid();
        } // if 



        // дальше отправляем сообщение пользователю
        await service.SendAsync(account.Email, "Подтверждения сброса пароля"
            , $"Подтверждение {code.Code}");

        return Ok(account.Id);
    } // UpdatePasswordAsync

    // подтверждения нового пароля
    [HttpPut("reset-password")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] Models.Dtoes.Form.Password password)
    {
        // поиск
        var account = await context.GetEntityIdAsync<Models.Entities.Account>
                       (e => e.Id == password.Id);

        // если не найден
        if (account is null) return NotFound();

        // если найден меняем
        account.Password = BCrypt.Net.BCrypt.HashPassword(password.PasswordValue);

        // обновили
        await context.UpdateEntityAsync(account);
        return Ok();
    } // ResetPasswordAsync

    // эхо для проверки
    [Authorize]
    [HttpGet("echo")]
    public IActionResult Echo() => Ok();

} // AuthController

