using GeoAnalytics.Models;
using GeoAnalytics.Controllers.Repository.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Proxies.Internal;
using System.Collections.Immutable;

namespace GeoAnalytics.Controllers.Repository.Implementing;
// Реализация репозитория для работы с сущностями
public class EntityRepository(GeoAnalyticContext context) : IEntityRepository
{

    public DbSet<T> GetAllProvider<T>() where T : class => context.Set<T>();
    // Метод для получения всех сущностей определенного типа
    public Task<List<T>> GetAllEntitiesAsync<T>() where T : class => context.Set<T>().ToListAsync();

    // Метод для получения сущности по ее идентификатору
    public async Task<T> GetEntityIdAsync<T>(Func<T, bool> expr) where T : class
    {
        // получаем сущность по ид
        var get = await GetAllEntitiesAsync<T>();
        var search = get.FirstOrDefault(expr);
               
        // возвращаем найденную сущность
        return search ?? default!;
    } // GetEntityIdAsync

    // Метод для добавления новой сущности
    public async Task AddEntityAsync<T>(T entity) where T : class
    {
        // добавляем сущность в контекст
        context.Set<T>().Add(entity);
        await context.SaveChangesAsync();
    } // AddEntityAsync

    // Метод для обновления существующей сущности
    public async Task UpdateEntityAsync<T>(T entity) where T : class
    {
        // обновляем сущность в контексте
        context.Set<T>().Update(entity);
        await context.SaveChangesAsync();
    } // UpdateEntityAsync

    // Метод для удаления сущности по ее идентификатору
    public async Task<bool> DeleteEntityAsync<T>(int id) where T : class
    {
        // поиск
        var entity = await GetEntityIdAsync<T>(e => (e as dynamic).Id == id);
        // удаляем сущность из контекста
        context.Set<T>().Remove(entity);
        return await context.SaveChangesAsync() > 0;
    } // DeleteEntityAsync

    // метод для добавления множества сущностей
    public async Task AddEntitiesAsync<T>(IEnumerable<T> entities) where T : class
    {
       
        // добавляем
        context.Set<T>().AddRange(entities);
        // сохраняем
        await context.SaveChangesAsync();
    } // AddEntitiesAsync

} // EntityRepository

