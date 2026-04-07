using GeoAnalytics.Controllers.Repository.Contracts;
using GeoAnalytics.Controllers.Service;
using GeoAnalytics.Controllers.Service.Contracts;
using GeoAnalytics.Models.Dtoes;
using GeoAnalytics.Models.Dtoes.Analysis;
using GeoAnalytics.Models.Other;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NetTopologySuite.Geometries;
using Org.BouncyCastle.Asn1;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
namespace GeoAnalytics.Controllers;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AnalysisController(
    IEntityRepository context,
    IAnalysisCompanyPlaces contextAnalysis, 
    IMapService service)
    : ControllerBase
{
    // получение списка истории аналитики
    [HttpGet("get-history-analysis-by-id/{id}")]
    public async Task<IActionResult> HistoryAnalysisAsync(int id)
    {
        // получаем список
        var people = await context
            .GetEntityIdAsync<Models
            .Entities.People>
          (e => e.Id == id);
               

        // возвращаем данные
        return Ok(people.AnalysisHistories
                        .Where(e => !e.Accept)
                        .Select(e => new
                        {
                            e.Id,
                            e.Concurrency,
                            e.Density,
                            e.Distance,
                            e.Uniqueness,
                            e.Total,
                            e.Point.X,
                            e.Point.Y,
                            e.Accept
                        }));
    } // HistoryAnalysisAsync

    // проверка зоны для анализа
    [HttpPost("define-analysis-zone")]
    public IActionResult AnalysisZone([FromBody] Models.Dtoes.Form.AnalysisData data)
    {
        var result = contextAnalysis.AnalysisArea(data.Place, data.Radius);
        return Ok(result);
    } // AnalysisZone


    // анализ конкуренции
    // в заданной точке и заданным радиусом
    [HttpPost("competition")]
    public async Task<IActionResult> CompetitionAsync([FromBody] Models.Dtoes.Form.AnalysisData competition)
    {

        // вытаскиваем из бд компании
        var company = await context
            .GetEntityIdAsync<Models
            .Entities.Company>(e => e.Id == competition.CompanyId);
        // загружаем
        var res = contextAnalysis
            .Competition(competition.Place,
            company!,
            competition.Radius);
        // возвращаем ответ
        return Ok(res);
    } // CompetiotionAsync

    // анализ расстояния
    [HttpPost("distance")]
    public async Task<IActionResult> DistanceAsync([FromBody] Models.Dtoes.Form.AnalysisData data)
    {

        // поиск заданной компании 
        var company = await context.GetEntityIdAsync<Models.Entities.Company>(e => e.Id == data.CompanyId);

        // результат
        var result = contextAnalysis.Distance(data.Place, company, data.Radius);

        // возвращаем результат 
        return Ok(result);
    } // DistanceAsync 

    // анализ плотности
    [HttpPost("density")]
    public async Task<IActionResult> DensityAsync([FromBody] Models.Dtoes.Form.AnalysisData data)
    {

        // выгружаем компанию
        var company = await context.GetEntityIdAsync<Models.Entities.Company>(e => e.Id == data.CompanyId);
        // загружаем результат
        var res = contextAnalysis.Density(data.Place, data.Radius, company);
        return Ok(res);
    } // DensityAsync

    // анализ уникальности вида деятельности
    [HttpPost("uniqueness")]
    public async Task<IActionResult> UniquenessAsync([FromBody] Models.Dtoes.Form.AnalysisData data)
    {

        // выгружаем компанию
        var company = await context.GetEntityIdAsync<Models.Entities.Company>(e => e.Id == data.CompanyId);
        // загружаем результат
        var res = contextAnalysis.Uniqueness
            (data.Place!, company, data.Radius);
        return Ok(res);
    } // UniquenessAsync


    // общий результат 
    [HttpPost("total-score")]
    public async Task<IActionResult> GeneralScoreAsync(
        [FromBody] Models.Dtoes.Form.AnalysisData data)
    {

        // компания
        var company = await context
            .GetEntityIdAsync<Models
            .Entities.Company>(e => e.Id ==
            data.CompanyId);

        // конкуренция
        var competition = contextAnalysis
           .Competition(data.Place, company,
             data.Radius);
        // дистанция  
        var distance = contextAnalysis
            .Distance(data.Place,
            company!, data.Radius);
        // уникальность
        var uniqueness = contextAnalysis
            .Uniqueness(data.Place,
            company, data.Radius);
        // плотность
        var density = contextAnalysis
            .Density(data.Place,
             data.Radius, company);

        // результат
        var res = contextAnalysis.TotalScore(competition.Score
             , distance.Score,
             density.Score,
             uniqueness.Score);

        // итог
        res = Math.Max(0, Math.Min(1, res));
        var percent = res * 100; // 100%

        // по компании воспроизводим 
        var companyFind = await context?.GetEntityIdAsync<Models.Entities.Company>
                 (e => e.Id == data.CompanyId)!;
        // используем 
        var peopleId = companyFind.PeopleId;

        // формируем
        var history = new Models.Entities.AnalysisHistory()
        {
            PeopleId = peopleId,
            Total = percent,
            Concurrency = competition.Score,
            Distance = distance.Score,
            Uniqueness = uniqueness.Score,
            Density = density.Score,
            Point = new NetTopologySuite
                        .Geometries
                        .Point(data.Place.X, data.Place.Y)
        };

        // проверка на то что если есть такая же точка
        var find = await context.GetAllEntitiesAsync<Models.Entities.AnalysisHistory>();
        var first = find.Find(e => e.Point == history.Point);

        // проверка если есть такая в компании то не сохраняем а если
        // нету то сохраняем
        // сделано если производится анализ собственной точки компании то не сохранять а если анализируется новая точка то сохранять
        var companyPlaces = await context.GetAllEntitiesAsync<Models.Entities.CompanyPlace>();
        var findPlace = companyPlaces.Find(e => e.Point == history.Point);

        // если нету такой точки в истории и нету такой точки в компании то сохраняем
        if (first is null && findPlace is null)
        {
            // сохраняем
            await context.AddEntityAsync(history);
        } // if      

        // возвращаем успешный результат
        return Ok(new
        {
            Total = res,
            Concurrency = competition.Score,
            Distance = distance.Score,
            Density = density.Score,
            Uniqueness = uniqueness.Score
        });
    } // GeneralScoreAsync 

    // рекомендации для расположения новой точки
    [HttpGet("recommendation/{id}")]
    public async Task<IActionResult> 
        RecommendationAsync(int id)
    {
        // список всех адресов
        var addresses = await context.GetAllEntitiesAsync<Models.Entities.Address>();
        // список всех точек
        var companyPlaces = await context
            .GetEntityIdAsync<Models.Entities
            .Company>(e => e.Id == id);

        // получаем список предприятий имеющие точки
        var people = await context.GetEntityIdAsync<Models.Entities.People>(e => e.Id == id);




        // результат отбор по тем точкам где их больше 3 и для каждой компании рекомендации
        var result = people.Companies.Where(e => e.CompanyPlaces.Count > 3)
            .Select(e => 
        {
                        

            // избежание bbox для оптимизации
            var min = new Point(e.CompanyPlaces.Min(p => p.Point.X), e.CompanyPlaces.Min(p => p.Point.Y));
            var max = new Point(e.CompanyPlaces.Max(p => p.Point.X), e.CompanyPlaces.Max(p => p.Point.Y));

            // радиус возьмем
            // n - точек * ср.площадь
            // радиус это площадь круга в который поместятся все точки
            int radius = e.CompanyPlaces.Count
            * (int)e.CompanyPlaces.Average(e => e.Area);

            return new
            {
                e.Name,
                e.Id,
                Recommendations =
            contextAnalysis
            .Recommendation(e, min, max, radius)
            .Select(async e => new
            {
                Result = e.Item2,
                e.Item1.X,
                e.Item1.Y,
                Placement = await service.GeoCodeStreetAsync(e.Item1.X, e.Item1.Y)
            }).Select(e => e.Result)
            };
        });
          

        return Ok(result);
} // RecommendationAsync

    // принятие точки
    [HttpPut("update-recommendation")]
    public async Task<IActionResult> ConfirmAcceptRecommendationAsync([FromBody] double[] coords)
    {
        // загрузили заданные точки
        var places = await context.GetAllEntitiesAsync<Models.Entities.AnalysisHistory>();
        // сформируем обьект
        var point = new Point(coords[0], coords[1]);
        // поиск
        var find = places.Find(e => e.Point == point);

        // если не найдено нечего не делаем возвращаем контекст
        if (find is null) return Ok();

        // изменяем
        find!.Accept = true;

        // обновили
        await context.UpdateEntityAsync(find);
        return Ok();
    } // ConfirmAcceptRecommendationAsync
} // AnalysisController
