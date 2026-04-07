using GeoAnalytics.Models.Enums;
using GeoAnalytics.Models.Entities;



namespace GeoAnalytics.Models.Repository;
// генерация данных 
public static class ImplementPeoples
{
    // ссылка на полные имена
    public static string[] Fullnames = [
     "Иванов Георгий Никитович",
    "Петров Александр Иванович",
    "Сидоров Дмитрий Алексеевич",
    "Федоров Максим Павлович",
    "Васильев Николай Сергеевич",
    "Кузнецов Игорь Михайлович",
    "Попов Антон Владимирович",
    "Морозовенко Виктор Константинович",
    "Новикова Валентина Олеговна",
    "Смирнова Евгения Петровна",
     "Иванова Алена Олеговна",
     "Петрова Мария Сергеевна",
     "Сидорова Анна Дмитриевна",
     "Федорова Светлана Николаевна",
];
    // ссылка на паспорта
    public static string[] Passports = [
        "1210 455678",
    "1112 234567",
    "1016 345678",
    "1315 876543",
    "1418 123456",
    "1519 654321",
    "1620 987654",
    "1725 567890",
    "1800 345678",
    "1909 234567",
    "0001 104567",
    "0711 634567",
    "2523 734567",
    "2228 734511",
    "2121 734567",
    "2525 401012",
    "4788 875422",
    "5551 222535",
    "0202 243751",
    "0388 475412",
    "7878 542423"

    ];


    // ссылка на файлы в репозитории
    public static List<string> RepositoryFiles => Directory
                     .GetFiles("wwwroot\\images")
                     .Select(s => s.Split("\\")[^1]).ToList();

    // ссылка  на мужской названия файла
    public static string[] Mans => RepositoryFiles
                             .Where(s => s.Split('_')[0] == "man").ToArray();

    // ссылка  на мужской названия файла
    public static string[] Womans = RepositoryFiles
                             .Where(s => s.Split('_')[0] == "woman").ToArray();

    // ссылка на фамилии
    public static string[] Surnames => Fullnames.Select(s => s.Split(' ')[0])
        .Distinct()
        .ToArray();

    // ссылка на имена
    public static string[] Names => Fullnames.Select(s => s.Split(' ')[1])
        .Distinct()
        .ToArray();

    // ссылка на отчества
    public static string[] Patronymics => Fullnames.Select(s => s.Split(' ')[2])
        .Distinct()
        .ToArray();



    // женские фамилии
    private static string[] WomansSurnames => Surnames
        .Where(IsWomen)
        .ToArray();


    // женские имена
    private static string[] WomansNames => Names
        .Where(IsWomen)
        .ToArray();

    // женские отчества
    private static string[] WomansPatronymic => Patronymics
        .Where(IsWomen)
        .ToArray();

    // мужские фамилии
    private static string[] MansSurnames => Surnames
        .Where(IsMale)
        .ToArray();

    // мужские имена
    private static string[] MansNames => Names
        .Where(IsMale)
        .ToArray();

    // мужские отчества
    private static string[] MansPatronymic => Patronymics
        .Where(IsMale)
        .ToArray();


    private static bool IsMale(string word) => word[^1] != 'а'
        && word[^1] != 'я';
    private static bool IsWomen(string word) => !IsMale(word);

    private static string CrPhoneNumber(int id)
    {
        var country = "+7";
        var region = "949";
        var partOne = (Random.Shared.Next(1, 7) * 100) + id;
        var partTwo = Random.Shared.Next(22, 70) + id;
        var partThree = Random.Shared.Next(25, 50) + id;
        //          +7       949      100       25           30
        return $"{country} {region} {partOne} {partTwo} {partThree}";
    } // CrPhoneNumber

    // генерация мужчины
    private static People GenMale(int id) => new()
    {
        Id = id,
        Surname = MansSurnames[Random.Shared.Next(0, MansSurnames.Length)],
        Name = MansNames[Random.Shared.Next(0, MansNames.Length)],
        Patronymic = MansPatronymic[Random.Shared.Next(0, MansPatronymic.Length)],
        PhoneNumber = CrPhoneNumber(id),
        Path = Mans[Random.Shared.Next(0, Mans.Length)],
        Passport = Passports[id],
        Gender = Gender.Male,
        IsDeleted = false,
        CreatedAt = DateTime.UtcNow,
    };

    // генерация женщины
    private static People GenFemail(int id) => new()
    {
        Id = id,
        Surname = WomansSurnames[Random.Shared.Next(0, WomansSurnames.Length)],
        Name = WomansNames[Random.Shared.Next(0, WomansNames.Length)],
        Patronymic = WomansPatronymic[Random.Shared.Next(0, WomansPatronymic.Length)],
        PhoneNumber = CrPhoneNumber(id),
        Path = Womans[Random.Shared.Next(0, Womans.Length)],
        Passport = Passports[id],
        Gender = Gender.Female,
        IsDeleted = false,
        CreatedAt = DateTime.UtcNow
    };

    // создание аккаунтов 
    public static Account GetAccount(int id, Status status) => new()
    {
        Id = id,
        Username = "user-" + id,
        Status = status,
        PeopleId = id
    };

    static bool IsEnd(int i, int number) => i <= number;

    // 2 - вариант

    // проверка 
    private static People GetMaleIndex(int i) => IsEnd(i, 9)
            ? GenMale(i) : GenFemail(i);

    // проверка
    public static Account GetAccountIndex(int i)
        => IsEnd(i, 12) 
        ? GetAccount(i, Status.Enterpriser)
        : GetAccount(i, Status.Admin);


    // генерация аккаунтов
    public static IEnumerable<Account> GetAccounts(int n)
        => Enumerable.Range(1, n).Select(GetAccountIndex);


    // генерация людей
    public static IEnumerable<People> GetPeoples(int n)
             => Enumerable.Range(1, n).Select(GetMaleIndex);




    // сборщик 
    // 1 - вариант генерации
    public static People Builder(int id)
    {
        // ссылаемся элемент через сгенерированные индекса
        var surname = Surnames[Random.Shared.Next(0, Surnames.Length)];
        var name = Names[Random.Shared.Next(0, Names.Length)];
        var patronymic = Patronymics[Random.Shared.Next(0, Patronymics.Length)];
        var passport = Passports[id];
        var gender = IsMale(surname) && IsMale(name) && IsMale(patronymic);
        var male = Mans[Random.Shared.Next(0, Mans.Length)];
        var female = Womans[Random.Shared.Next(0, Womans.Length)];


        // ссылка на обьект
        var person = new People
        {
            Id = id,
            Surname = gender ? MansSurnames[Random.Shared.Next(0, MansSurnames.Length)]
                      : WomansSurnames[Random.Shared.Next(0, WomansSurnames.Length)],
            Name = gender ? MansNames[Random.Shared.Next(0, MansNames.Length)] :
                            WomansNames[Random.Shared.Next(0, WomansNames.Length)],
            Patronymic = gender ? MansPatronymic[Random.Shared.Next(0, MansPatronymic.Length)]
                                : WomansPatronymic[Random.Shared.Next(0, WomansPatronymic.Length)],
            Passport = passport,
            Gender = gender ? Gender.Male : Gender.Female,
            Path = gender ? male : female
        };

        return person;
    } // Builder

} // ImplementPeoples

