using GeoAnalytics.Models.Configuration;
using GeoAnalytics.Models.Dtoes.Form;
using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.SoftDeletes;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Bcpg;

namespace GeoAnalytics.Models.Entities;

// данная сущность
// будет хранить основные данные о людях
[EntityTypeConfiguration(typeof(PeopleConfiguration))]
public class People : ITrackingEntityChange
{
    // ИД
    public int Id { get; set; }

    // Фамилия
    public string Surname { get; set; } = "";

    // Имя
    public string Name { get; set; } = "";

    // Отчество
    public string Patronymic { get; set; } = "";
    
    // номер телефона
    public string PhoneNumber { get; set; } = "";

    // Путь фотографии
    public string? Path { get; set; }

    // Паспорт если у нас просто комментатор
    public string? Passport { get; set; }

    // Пол
    public Gender Gender { get; set; }    

    // Аккаунт
    // связь один к одному
    public virtual Account Account { get; set; } = default!;

   
    // список задач
    public virtual ICollection<Entities.Task> Tasks { get; set; } = [];
   
    // Владелец компании
    // связь такова что может быть много компаний у одного человека
    public virtual ICollection<Company> Companies { get; set; } = [];

    // Список аналитики
    public virtual ICollection<Models.Entities.AnalysisHistory> AnalysisHistories { get; set; } = [];


    // Для мягкого удаления
    public bool IsDeleted { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
} // People

