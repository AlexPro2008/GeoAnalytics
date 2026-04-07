using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GeoAnalytics.Models.JWT;
public static class AuthOptions
{
    public readonly static string ISSUER = "GeoAnalytic"; // издатель токена
    public readonly static string AUDIENCE = "ReactClient"; // потребитель токена
    public readonly static string KEY = "geoappkey";   // ключ для шифрации
    
    public static SymmetricSecurityKey GetSymmetricSecurityKey()
     =>  new(Encoding.ASCII.GetBytes(KEY));
    
} // AuthOptions