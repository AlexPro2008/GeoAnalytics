using GeoAnalytics.Models.Enums;

namespace GeoAnalytics.Models;
// Конвертация из типы точек в приблизительный радиус зоны влияния
public static class ConvertTypeGeoPointRadius
{
    // словарь для определения радиуса зоны влияния в метрах
    // лучше так ибо при вызове метода не будет каждый раз создаваться новый словарь
    public  static Dictionary<TypeCompanyPlace,int> radius = new()
         {
             // Зоны влияния 
             { TypeCompanyPlace.Warehouse ,150} // склада 
             ,{TypeCompanyPlace.Store,50} // магазин
             , {TypeCompanyPlace.Office,30} // офис
             , {TypeCompanyPlace.Factory,250} // фабрика             ,
                                          
         };
    public static int ConvertTypeGeoPoints(TypeCompanyPlace point)
              => radius.TryGetValue(point, out int value) ? value : 1000;

} // ConvertTypeGeoPointRadius

