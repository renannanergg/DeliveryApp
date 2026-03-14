using Confluent.Kafka;
using DeliveryApp.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace DeliveryApp.Infrastructure.Messaging;

public class KafkaProducer : IMessageProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer(IConfiguration configuration)
    {
        var config = new ProducerConfig
        {

            BootstrapServers = configuration["KafkaConfig:BootstrapServers"],
            ClientId = configuration["KafkaConfig:ClientId"],
            Acks = Acks.All
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishEventAsync<T>(string topic, T message) where T : class
    {
        var jsonPayload = JsonSerializer.Serialize(message);

        var kafkaMessage = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString(),
            Value = jsonPayload
        };

        await _producer.ProduceAsync(topic, kafkaMessage);
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}