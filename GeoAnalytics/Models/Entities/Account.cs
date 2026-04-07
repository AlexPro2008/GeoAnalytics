using GeoAnalytics.Models.Entities;
using GeoAnalytics.Models.Configuration;
using GeoAnalytics.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeoAnalytics.Models.SoftDeletes;

namespace GeoAnalytics.Models.Entities;

// таблица для хранения аккаунтов пользователей
[EntityTypeConfiguration(typeof(AccountConfiguration))]
public class Account : ITrackingEntityChange
{
    // ИД
    public int Id { get; set; }

    // логин   
    public string Username { get; set; } = string.Empty;

    // хеш-пароль       
    public string Password { get; set; } = "";

    // почта
    public string Email { get; set; } = "";  

    // статус пользователя
    public Status Status { get; set; }
    

    // связь
    // отношения 1 : 1
    public int? PeopleId { get; set; }
    public virtual People People { get; set; } = default!;

    // верификационный код  
    public virtual List<VerificationCode> VerificationsCode { get; set; } = default!;

    // мягкое удаление
    public bool IsDeleted { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
} // Account

