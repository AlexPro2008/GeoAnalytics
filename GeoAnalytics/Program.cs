// для решения проблемы ввода дробных чисел в поля типа number
using GeoAnalytics.Controllers.Filter;
using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Repository.Implementing;
using GeoAnalytics.Controllers.Service;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Controllers.Service.Implementing;
using GeoAnalytics.Models;
using GeoAnalytics.Models.JWT;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// построение приложения
var builder = WebApplication.CreateBuilder(args);

// для решения проблемы с временем в PostgreSQL
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// добавление JWT аутенфикации и авторизации
// These will eventually be moved to a secrets file, but for alpha development appsettings is fine
var validIssuer = builder.Configuration.GetValue<string>("JwtTokenSettings:ValidIssuer");
var validAudience = builder.Configuration.GetValue<string>("JwtTokenSettings:ValidAudience");
var symmetricSecurityKey = builder.Configuration.GetValue<string>("JwtTokenSettings:SymmetricSecurityKey");

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.IncludeErrorDetails = true;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ClockSkew = TimeSpan.Zero,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = validIssuer,
            ValidAudience = validAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(symmetricSecurityKey!)
            ),
        };
    });

// добавление функционала MVC
builder.Services.AddControllersWithViews();
// здесь используем Scoped-сервис он работает в рамках одного запроса
// и при каждом новом запросе создается новый экземпляр класса
// регистрация контекста БД
builder.Services.AddScoped<GeoAnalyticContext>();
// регистрация репозитория для работы с сущностями
builder.Services.AddScoped<IEntityRepository, EntityRepository>();
// регистрация репозитория для аутентификации
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
// регистрация репозитория для аналитики
builder.Services.AddScoped<IAnalysisCompanyPlaces, AnalysisCompanyPlaces>();
// регистрация сервиса для получение данных
builder.Services.AddSingleton<IMapService, YandexMapService>();
// регистрация сервиса для создания токена
builder.Services.AddScoped<TokenService>();
// регистрация сервиса для формирования ответов smtp
builder.Services.AddScoped<IEmailService, EmailService>();
// добавление кеша
builder.Services.AddMemoryCache();
// регистрация фильтра для обработки исключениями контроллера
builder.Services.AddControllers(op =>
{
    var filters = op.Filters;

    // чтобы приходил ответ на русском языке про 500 - ошибку
    filters.Add<GlobalExceptionFilter>();
    // чтобы приходел список ошибок это 400 ошибка 
    filters.Add<GlobalValidationExceptionFilter>();
});

// добавление поддержки аутентификации по JWT-токенам
// builder.Services.AddJwtAuthentication(builder.Configuration);
// отключаем чтобы сервер мог посылать нормальный массив ошибок 
builder.Services.Configure<ApiBehaviorOptions>(opt =>
{
    opt.SuppressModelStateInvalidFilter = true;
});


// соединиие с БД
var connection = builder
    .Configuration
    .GetConnectionString("DbConnection");
builder
    .Services
    .AddDbContext<GeoAnalyticContext>(options => options
        // подключение lazy loading, сначала установить
        // NuGet-пакет Microsoft.EntityFrameworkCore.Proxies
        .UseLazyLoadingProxies()
        // используем MySql 
        .UseNpgsql(connection!, x => x.UseNetTopologySuite())
        // добавляем интерсепортор для перехватывания
        // логики удаления
        .AddInterceptors(new TrackingEntityChangeInterceptor())
   );


// ссылка на build
var app = builder.Build();


// добавление сервиса CORS (Cross Origin Resource Sharing)
// для разрешения запросов к серверу от других доменов
// т.е. от клиентских приложений, созданных в других проектах
builder.Services.AddCors();


// настройка CORS - разрешаем обрабатывать все источники запросов
// и все виды REST-запросов
app.UseCors(builder => builder.AllowAnyOrigin()
.AllowAnyMethod().AllowAnyHeader());

// app.UseMiddleware<ApiKeyMiddleware>();

// используем для поставки поток файлов к стороне клиента
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images")),
    RequestPath = "/images"
});

// разрешение работы маршрутизации
app.UseRouting();

// JWT 
app.UseAuthentication();
app.UseAuthorization();


// добавляем для аутентификация и авторизации
app.MapControllers();
app.Run();