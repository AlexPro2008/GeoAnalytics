namespace GeoAnalytics.Controllers.Service.Contracts;
// обязывает выполнить контракт методов
// проделываем для независимости от провайдера
// SOLI(D)
public interface IMapService
{
    // реализация возвращения координатов через адрес
    public Task<(double, double)> GeoCodeAsync(string address);

    // реализация возвращаения адреса через координаты
    public Task<string> GeoCodeStreetAsync(double x, double y);
} // IServiceMap

