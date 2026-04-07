using Microsoft.EntityFrameworkCore;

namespace GeoAnalytics.Controllers.Repository.Contracts;
// Интерфейс репозитория для работы с сущностями
public interface IEntityRepository
{

    // Метод который явно указывает провайдера
    public DbSet<T> GetAllProvider<T>() where T : class;

    // Метод для получения всех сущностей определенного типа
    public Task<List<T>> GetAllEntitiesAsync<T>() where T : class;

    // Метод для получения сущности по ее идентификатору
    public Task<T> GetEntityIdAsync<T>(Func<T,bool> expr) where T : class;

    // Метод для добавления новой сущности
    public Task AddEntityAsync<T>(T entity) where T : class;

    // метод для добавления множества сущностей
    public Task AddEntitiesAsync<T>(IEnumerable<T> entities) where T : class;

    // Метод для обновления существующей сущности
    public Task UpdateEntityAsync<T>(T entity) where T : class;

    // Метод для удаления сущности по ее идентификатору
    public Task<bool> DeleteEntityAsync<T>(int id) where T : class;


} // IEntityRepository

