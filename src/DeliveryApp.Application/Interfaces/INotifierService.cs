namespace DeliveryApp.Application.Interfaces;

public interface INotifierService
{
    Task HandleNotificationAsync(string topic, string messageJson);
}