using System.ComponentModel.DataAnnotations;

namespace GeoAnalytics.Models.Dtoes.DtoFront;
public record People(int Id,[Required] string Surname,
    [Required] string Name, 
    [Required] string Patronymic, 
    [Required] string Number,
    [Required] string Passport,
    string Path, [Required] int Gender);
