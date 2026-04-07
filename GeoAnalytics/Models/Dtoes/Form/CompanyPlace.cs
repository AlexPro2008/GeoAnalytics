using GeoAnalytics.Models.Enums;

namespace GeoAnalytics.Models.Dtoes.Form;
public record CompanyPlace(int Id,
    string Name,string? Description,
    bool IsMain,double X,double Y,int Area,
    int Type,int CompanyId,string Placement);