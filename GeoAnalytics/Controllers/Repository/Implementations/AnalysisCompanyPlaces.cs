using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Models;
using GeoAnalytics.Models.Dtoes.Analysis;
using GeoAnalytics.Models.Dtoes.Result;
using GeoAnalytics.Models.Other;
using GeoAnalytics.Models.RepositoryGenerationsEntities;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.Noding;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using static GeoAnalytics.Models.Other.ActionEntity;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace GeoAnalytics.Controllers.Repository.Implementing;
public class AnalysisCompanyPlaces(IEntityRepository context)
    : IAnalysisCompanyPlaces
{

    // зона для анализа
    public bool AnalysisArea(Place place, int radius)
    {
        // провайдер
        // проверяем есть ли точки
        var provider = context.GetAllProvider<Models.Entities.CompanyPlace>();
        // формируем центр
        var point = new Point(place.X, place.Y);

        // формируем радиус
        var check = provider.Where(e => EF.Functions
        .IsWithinDistance(e.Point, point, radius, true))
                                   .Any();
        return check;
    } // AnalysisArea

   
    // нормализация идеальной дистанции 
    // ф-н максимум в оптимальной стороне дистанции
    // и сразу же спад в обеих коэффицентах
    static double GausseIdealDistanceScore(double d, double optimal, double spread) =>
            Math.Exp(-((d - optimal) * (d - optimal)) / (2 * spread * spread));


    // константа для определения модели земли
    const int SRID = 4326;
    // анализ конкуренции
    // в заданной точке и заданным радиусом

    // Считаем количество наших точек входящий в радиус
    // значит высчет радиусом это 
    // iter_point.Dist(cur_point) <= radius
    // places - кеш

    // Пользователь выбирает точку
    // затем окружает радиус в дистанции
    // а дальше выбирает выбор анализа 
    // и присылает данные на back 
    // back анализирует отдает 
    public Concurrency Competition
        (Place place, Models.Entities.Company company
        , int radius)
    {
        // собираем обьект для радиуса
        var rPoint = new Point(place.X, place.Y)
        {
            SRID = SRID
        };

        // расчет входящих точек всех компании
        // фильтруем всех точки входящие в радиус
        // производим в стереометрическую проекцию
        var inR = context.GetAllProvider<Models.Entities.CompanyPlace>()
            .Where(e => EF.Functions
                             .IsWithinDistance(e.Point,
                             rPoint,
                             radius, true) && e.Type == Models.Enums.TypeCompanyPlace.Store);



        // точки заданного предпринимателя
        var ownPlace = inR.Count(e => e.CompanyId
        == company.Id);
        // точки других предпринимателей
        var otherPlace = inR.Count(e => e.CompanyId
        != company.Id && e.Company.KindActivityId == company.KindActivityId);
        // точки с таким же типом
        var sameActivityType = inR.Count(e => e.CompanyId != company.Id
        && e.Company.KindActivityId != company.KindActivityId
        && e.Company.KindActivity.Type ==
        company.KindActivity.Type);

        // взвешенное давление конкурентов
        var weightedPressure = (otherPlace * 0.6) + (sameActivityType * 0.4);

        // конкурентноспособность отношения
        // Тоесть мы берем пропорцию наших точек к общему давлению на рынке, включая наши точки и конкурентов
        // если нас больше то мы более конкурентоспособны, если меньше то менее конкурентоспособны
        var total = ownPlace + weightedPressure;
        double score = total == 0 ? 1.0 :
            (double)ownPlace / total;
        // возвращаем
        return new(ownPlace,
            otherPlace, sameActivityType, score);
    } // Concurrency



    // анализ расстояния
    // расстояния до ближайшей своей точки
    // расстояния до ближайшего конкурента   
    public Distance Distance(Place cur,
        Models.Entities.Company company, int radius
      )
    {
        // точка 
        var point = new Point(cur.X, cur.Y)
        {
            SRID = SRID
        };
        // провайдер
        var provider = context.GetAllProvider<Models.Entities.CompanyPlace>();
        // считаем точки которые вошли в заданный радиус 
        var inRadius = provider.Include(e => e.Company)
                             .ThenInclude(e => e.KindActivity)
                             .Where(e => EF.Functions
                             .IsWithinDistance(e.Point, point,
                             radius, true) && e.Type == Models.Enums.TypeCompanyPlace.Store);

        // Минимальная расстояние до своей точки
        var ownFilter = inRadius.Where(e => e.CompanyId == 
        company.Id && e.Point.Distance(point) > 0);
        
        // собственно оценка 
        double ownScore;
        double minDistanceOwn = 0;

        // проверка на наличие своих точек в радиусе
        if (ownFilter.Any())
        {
            minDistanceOwn = ownFilter
                .Min(e => (double?)e.Point.Distance(point)) ?? 0;
            // оптимум
            // для идеальной дистанции
            var optim = radius * 0.3;
            // разброс
            var spread = radius * 0.2;
            ownScore = GausseIdealDistanceScore(minDistanceOwn, optim, spread);
          
        }
        else
        {
            ownScore = 1; // Идеальная оценка, если своих точек нет
        } // if 

        // проверка на наличие конкурентов в радиусе
        var concurrencyFilter = inRadius.Where(e => 
        e.CompanyId != company.Id 
        && e.Company.KindActivityId == company.KindActivityId);

        // оценка
        double concurrencyScore;
        double minDistConcurrency = 0;

        // проверка если есть конкуренты
        if (concurrencyFilter.Any())
        {
            // минимальная дистанция до конкурентов
            minDistConcurrency = concurrencyFilter
                .Min(e => (double?)e.Point.Distance(point)) ?? 0;
            // чем дальше конкуренты тем лучше
            // сигмоида
            var center = radius * 0.4;
            // крутизна радиуса
            var k = 5.0 / radius;            
            // оценка по сигмоиде
            concurrencyScore = 1 / (1 + Math.Exp(-k *
                (minDistConcurrency - center)));
        }
        else
        {
            concurrencyScore = 1; // Идеальная оценка, если конкурентов нет
        } // if 


        // Похожий тип 
        double minGeneralTypeDistance = 0;
        double generalTypeScore;

        // поиск
        var generalTypeFilter = inRadius.Where(e => e.CompanyId != company.Id
         && e.Company.KindActivity.Type == e.Company.KindActivity.Type);

        // проверка если есть точки с таким же типом
        if (generalTypeFilter.Any())
        {
            // минимальная дистанция до точек с таким же типом
            minGeneralTypeDistance = generalTypeFilter
                .Min(e => (double?)e.Point.Distance(point)) ?? 0;
            // оптимум для такого же типа
            var optimType = radius * 0.5;
            // разброс для такого же типа
            var spreadType = radius * 0.3;
            generalTypeScore = GausseIdealDistanceScore(minGeneralTypeDistance, optimType, spreadType);

        }
        else
        {
            generalTypeScore = 0.85; // Хорошая оценка, если нет точек с таким же типом
        } // if 

        // общая оценка
        var score = (ownScore * 0.35) + (concurrencyScore * 0.45) + (generalTypeScore * 0.20);

        return new(minDistanceOwn, minGeneralTypeDistance, minDistConcurrency, score);
    } // Distance

    // Плотность точек на заданный радиус
    // площадь 
    public Density Density(Place place,
        int radius, Models.Entities.Company company)
    {
        // точка
        var point = new Point(place.X, place.Y)
        {
            SRID = SRID
        };

        // провайдер
        var provider = context.GetAllProvider<Models
            .Entities
            .CompanyPlace>();

        // считаем кол входящих в радиус точек
        var curPlaces = provider.Where(e => EF.Functions
                             .IsWithinDistance(e.Point,
                             point,
                             radius, true)).ToList();


        // площадь круга
        var circleArea = Math.PI * radius * radius;

        // площадь общая
        // площадь собственных точек
        var ownArea = curPlaces.Where(e => e.CompanyId == company.Id)?
                           .Sum(e => e.Area) ?? 0;
        // площадь конкурентов
        var concurrencyArea = curPlaces.Where(e => e.CompanyId
              != company.Id && e.Company.KindActivityId
              == company.KindActivityId).Sum(e => e.Area);

        // площадь конкурентов но с пересекающим типом
        var typeArea = curPlaces.Where(e => e.CompanyId != company.Id &&
               e.Company.KindActivity.Type == company.KindActivity.Type)
                 .Sum(e => e.Area);

        // давление рынка
        var pressure = (concurrencyArea * 0.5)
                         + (typeArea * 0.3)
                         + (ownArea * 0.2);

        // Защита от нуля и нормализация давления
        var denominator = Math.Sqrt(circleArea) + pressure;
        var normalized = denominator > 0 ? pressure / denominator : 0;

        // оценка
        var score = 1 - normalized;


        // возвращение обьекта 
        return new(curPlaces!.Count, score);
    } // Density

    // уникальность такие же рядом точки
    public Uniqueness Uniqueness(Place place,
        Models.Entities.Company company, int radius)
    {
        // создаем точку
        var point = new Point(place.X, place.Y)
        {
            SRID = SRID
        };

        // провайдер
        var provider = context.GetAllProvider<Models
            .Entities.CompanyPlace>();

        // берем считаем дистанцию
        // конкуренты
        var inR = provider.Where(e =>
           EF.Functions.IsWithinDistance(e.Point,
           point, radius, true));
        // свои точки
        var own = inR.Count(e => e.CompanyId == company.Id);

        // конкуренты с таким же типом
        var concurrency = inR.Count(e => company.Id != e.CompanyId &&
           company.KindActivityId
           == e.Company.KindActivityId);

        // итог 
        var total = own + concurrency;

        // если есть результат
        // процент уникальности - это отношение своих точек к общему количеству точек в радиусе, включая конкурентов
        var score = total == 0 ? 1.0 : (double)own / total;

        // Почему не взяли смежные области
        // Потому что вероятность пересечения областей интуитивно низкая
        // нельзя предположить что именно смежный тип даст жесткую конкуренцию, а другой тип может быть комплементарным
        // может привести к математической погрешности и усложнению модели, а также к неоправданным предположениям о конкуренции между разными типами бизнеса
        // поэтому мы фокусируемся на прямой конкуренции внутри одного типа деятельности, что является более интуитивно понятным и практически применимым подходом для оценки уникальности в данном контексте
        return new(concurrency, score);
    } // Uniqueness

    // Общая оценка 
    public double TotalScore(
    double concurrency,
    double distance,
    double density,
    double uniqueness)
    {
        return
            (concurrency * 0.30) +
            (distance * 0.30) +
            (density * 0.20) +
            (uniqueness * 0.20);
    } // TotalScore 


    // Рекомендации 
    // Берем компанию 
    // для уточнения и вида деятельности
    public IEnumerable<(Place, double)> Recommendation(
        Models.Entities.Company company,
        Point? min, Point? max, int radius
        )
    {
        // кандидаты
        var candidates = new List<(Place, double)>(25);

        // 5 шагов в каждой оси
        int steps = 5;

        // генерация предела
        for (int i = 0; i < steps; i++,steps--)
        {
            for (int j = 0; j < steps; j++,steps--)
            {
                // формируем сетку из x и y в пределах min и max
                var x = min!.X + (max!.X - min.X) * i / (steps);
                var y = min!.Y + (max!.Y - min.Y) * j / (steps);
                // генерация точек
                var generate = new Place(x, y);

                // конкуренция
                var concurrency = Competition(generate, company, radius).Score;
                // дистанция
                var distance = Distance(generate, company, radius).Score;
                // плотность
                var density = Density(generate, radius, company).Score;
                // уникальность
                var uniqueness = Uniqueness(generate, company, radius).Score;
                // общая
                var total = TotalScore(concurrency, distance, density, uniqueness);

                // формируем результат
                candidates.Add((generate, total));
            } // for 
        } // for 

        // отображаем 10 лучших точек больше 65 %
        var best = candidates.DistinctBy(e => e.Item2)
                             .Where(e =>
                               e.Item2 >= 0.65)
                             .Take(10);
        return best;
    } // Recommendation

} // AnalysisCompanyPlaces

