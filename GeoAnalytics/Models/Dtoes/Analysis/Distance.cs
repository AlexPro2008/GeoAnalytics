namespace GeoAnalytics.Models.Dtoes.Analysis;
// дистанция до нашей ближайшей точки
// дистанция до конкуретной точки
// оценка 
public record Distance(double DistanceOwnPlace,
    double DistanceConcurrencyGeneralType,
    double DistanceConcurrency,double Score);
