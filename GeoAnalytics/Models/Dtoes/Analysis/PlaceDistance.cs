using GeoAnalytics.Models.Dtoes.Form;

namespace GeoAnalytics.Models.Dtoes.Analysis;
// CompanyPlace - указана ближайшая точка
// дистанция до нее
public record PlaceDistance(CompanyPlace CompanyPlace,double Distance);
