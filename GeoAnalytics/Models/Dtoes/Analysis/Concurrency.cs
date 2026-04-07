namespace GeoAnalytics.Models.Dtoes.Analysis;
// конкуренция
// количество точек входящий в указанный радиус
// количество чужих точек входящий в радиус
// количество с таким же видом деятельности
// количество точек с перескаемым типо деятельности
// оценка 
public record Concurrency(
    int CountOwnPlace,
    int CountConcurrencyPlace,
    int CountWithActivityType,
    double Score);

