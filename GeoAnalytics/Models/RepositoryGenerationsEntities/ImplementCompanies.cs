using GeoAnalytics.Models.Entities;

namespace GeoAnalytics.Models.RepositoryGenerationsEntities;

public static class ImplementCompanies
{
    
    // создание обьекта компании 
    public static Company Company(int id)
    {
        // генерация ид предпринимателя
        var peopleId = Random.Shared.Next(1, 6);
        // генерация ид категории
        var kindActivityId = Random.Shared.Next(1, 6);
        // возвращаем
        return new()
        {
            Id = id,
            Name = $"Компания {id}",
            Description = $"Описание компании {id}",
            PeopleId = peopleId,
            KindActivityId = kindActivityId,
            CreatedAt = DateTime.UtcNow
        };
    } // Company

    // формирование компаний
    public static IEnumerable<Company> Companies(int ids)
        => Enumerable.Range(1, ids + 1)
                     .Select(Company); 
} // ImplementCompanies

