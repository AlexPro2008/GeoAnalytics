using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace GeoAnalytics.Models.SoftDeletes;

// Здесь мы будем переопределять поведения удаления
// то есть если какая то сущность имеет поля и от наследовалась
// то к ней будем применено виртуальное удаление или мягкое удаление
public class TrackingEntityChangeInterceptor : SaveChangesInterceptor
{    
       
    // асинхронный метод
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, 
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        // здесь проверяем что если заданный контекст пустой
        if (eventData.Context is null) return base.SavingChangesAsync(eventData,result,cancellationToken);

       
        // дальше проходимся по всем сущностям в контексте
        foreach (var entry in eventData.Context.ChangeTracker.Entries<ITrackingEntityChange>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.Now;
                    break;               
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.Now;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.DeletedAt = DateTime.Now;
                    entry.Entity.IsDeleted = true;
                    break;
            } // switch
            
        } // foreach

        // возвращаем ссылку на результат
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    } // SavingChangesAsync
} // TrackingEntityChangeInterceptor

