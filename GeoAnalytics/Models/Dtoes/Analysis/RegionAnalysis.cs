using GeoAnalytics.Models.Entities;

namespace GeoAnalytics.Models.Dtoes.Analysis;
public record RegionAnalysis(IEnumerable<CompanyPlace> Concurrency,
    IEnumerable<CompanyPlace> CompanyPlaces,
    double Density,double Score);