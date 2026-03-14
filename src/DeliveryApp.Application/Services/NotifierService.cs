using DeliveryApp.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace DeliveryApp.Application.Services
{
    public class NotifierService : INotifierService
    {
        private readonly ILogger<NotifierService> _logger;

        public NotifierService(ILogger<NotifierService> logger)
        {
            _logger = logger;
        }

        public Task HandleNotificationAsync(string topic, string messageJson)
        {
            // Log para confirmar que o dado saiu do Kafka e chegou no seu código
            _logger.LogInformation(">>> SUCESSO: Mensagem processada pelo NotifierService!");
            _logger.LogInformation("Tópico: {topic} | Dados: {data}", topic, messageJson);

            return Task.CompletedTask;
        }
    }
}
