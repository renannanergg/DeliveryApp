namespace DeliveryApp.Domain.Interfaces;

public interface IMessageProducer
{
    Task PublishEventAsync<T>(string topic, T message) where T : class;
}