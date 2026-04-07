using GeoAnalytics.Models.Enums;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace GeoAnalytics.Models.Dtoes.Result;
public record CompanyPlace(int Id,double X,double Y,TypeCompanyPlace Type,string Name,string? Description,bool IsMain,string CompanyName,int CompanyId,
    string? Placement,double Area);
