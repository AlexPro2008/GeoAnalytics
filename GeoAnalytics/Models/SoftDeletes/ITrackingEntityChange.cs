namespace GeoAnalytics.Models.SoftDeletes;

// интерфейс для мягкого удаления
public interface ITrackingEntityChange
{
    // удален ли
    public bool IsDeleted { get; set; }

    // создание
    public DateTime? CreatedAt { get; set; }

    // удаление
  
    public DateTime? DeletedAt { get; set; }
    // Изменение
    public DateTime? UpdatedAt { get; set; }
    public void Undo()
    {
        UpdatedAt = null;
        DeletedAt = null;
    } // Undo
} // ISoftDelete

