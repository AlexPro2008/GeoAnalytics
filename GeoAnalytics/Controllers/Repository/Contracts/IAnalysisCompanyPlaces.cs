using GeoAnalytics.Models.Dtoes.Analysis;
using GeoAnalytics.Models.Entities;
using NetTopologySuite.Geometries;
using System.Drawing;
using Point = NetTopologySuite.Geometries.Point;

namespace GeoAnalytics.Controllers.Repository.Contracts;
public interface IAnalysisCompanyPlaces
{
    // проверка зоны для анализа
    public bool AnalysisArea(Place place,int radius);

    // анализ конкуренции
    // в заданной точке и заданным радиусом

    // Считаем количество наших точек входящий в радиус
    // значит высчет радиусом это 
    // iter_point.Dist(cur_point) <= radius
    // places - кеш
    public Concurrency Competition
        (Place place, 
        Models.Entities.Company company,      
        int radius);

    // анализ расстояния
    // расстояния до ближайшей своей точки
    // расстояния до ближайшего конкурента  
    public Distance Distance(Place cur, 
        Models.Entities.Company company,int radius);
    // Плотность точек на заданный радиус
    // площадь 
    public Density Density(Place place,       
        int radius, Models.Entities.Company company);

    // уникальность такие же рядом точки
    public Uniqueness Uniqueness(Place place,     
        Models.Entities.Company company, int radius);

    // Общая оценка 
    public double TotalScore(double concurrencyPoint,
        double distance, double density, double uniqueness);

    // Рекомендации 
    public IEnumerable<(Place, double)> Recommendation(Models.Entities.Company company,Point? min,Point? max,int radius);

} // IAnalysisCompanyPlaces

