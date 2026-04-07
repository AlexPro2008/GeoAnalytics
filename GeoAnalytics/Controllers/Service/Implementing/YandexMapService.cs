using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Entities;
using Microsoft.Extensions.Caching.Memory;
using NetTopologySuite.IO;
using System.Globalization;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace GeoAnalytics.Controllers.Service.Implementing;

public class YandexMapService : IMapService
{
    // для конвертирования из наименований в координаты
    private readonly string _apiKey = "0c483df8-0444-4391-9209-8a26a486a93b";
    // для получения списка улиц
    private readonly string _apiStreet = "45f4fa10-a81e-4b23-8cfe-f73d9264cebd";

    // метод преобразование координатных точек из адресов
    public async Task<(double, double)> GeoCodeAsync(string address)
    {
        // url
        var url =
      $"https://geocode-maps.yandex.ru/v1/?" +
      $"apikey={_apiKey}&format=json&geocode={Uri.EscapeDataString(address)}";

        // создаем клиента
        using var httpClient = new HttpClient();
        // получаем данные
        var json = await httpClient.GetStringAsync(url);
        // парсим
        using var doc = JsonDocument.Parse(json);

        var pos = doc
     .RootElement
     .GetProperty("response")
     .GetProperty("GeoObjectCollection")
     .GetProperty("featureMember")[0]
     .GetProperty("GeoObject")
     .GetProperty("Point")
     .GetProperty("pos")
     .GetString();

        var parts = pos!.Split(' ');
        return (double.Parse(parts[0], CultureInfo.InvariantCulture), double.Parse(parts[1], CultureInfo.InvariantCulture));
    } // GeoCodeAsync 


    // метод преобразование координатных точек из адресов
    public async Task<string> GeoCodeStreetAsync(double x, double y)
    {
        // url
        var url =
      $"https://geocode-maps.yandex.ru/v1/?" +
      $"apikey={_apiKey}&format=json&geocode={x},{y}&results=1&sco=latlong";

        // создаем клиента
        using var httpClient = new HttpClient();
        // получаем данные
        var json = await httpClient.GetStringAsync(url);
        // парсим
        using var doc = JsonDocument.Parse(json);

        var text = doc
     .RootElement
     .GetProperty("response")
     .GetProperty("GeoObjectCollection")
     .GetProperty("featureMember")[0]
     .GetProperty("GeoObject")
     .GetProperty("metaDataProperty")
     .GetProperty("GeocoderMetaData")
     .GetProperty("text")
     .GetString();

        return text!;
    } // GeoCodeAsync 

   

} // YandexMapService

