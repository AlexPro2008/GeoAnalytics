namespace GeoAnalytics.Controllers.Service.Contracts;

// для сервиса почты 
public interface IEmailService {
    Task SendAsync(string to, string subject,
        string message);
} // IEmailService