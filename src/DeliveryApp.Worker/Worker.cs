using Confluent.Kafka;
using DeliveryApp.Application.Interfaces;

namespace DeliveryApp.Worker;
public class Worker : BackgroundService
{

    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;
    private readonly ConsumerConfig _consumerConfig;
    private readonly INotifierService _notifierService;

    public Worker(ILogger<Worker> logger, IConfiguration configuration, INotifierService notifierService)
    {
        _logger = logger;
        _configuration = configuration;
        _notifierService = notifierService;
        _consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _configuration["KafkaConfig:BootstrapServers"],
            GroupId = _configuration["KafkaConfig:GroupId"],
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };
    }


    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig).Build();

        var topics = _configuration.GetSection("KafkaConfig:Topics").GetChildren().Select(x => x.Value).ToList();
        consumer.Subscribe(topics);

        _logger.LogInformation(">>> Notifier Worker conectado ao Kafka. Grupos: {group}. Tópicos: {topics}",
            _consumerConfig.GroupId, string.Join(", ", topics));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = consumer.Consume(stoppingToken);

                if (consumeResult != null)
                {
                    _logger.LogInformation("Mensagem capturada no tópico: {topic}", consumeResult.Topic);

                    // TODO : Service para notificar o cliente 
                    await _notifierService.HandleNotificationAsync(consumeResult.Topic, consumeResult.Message.Value);

                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Operação de consumo interrompida pelo sistema.");
                break;
            }
            catch (ConsumeException e)
            {
                _logger.LogError($"Erro técnico no consumo do Kafka: {e.Error.Reason}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem do Kafka.");
            }
        }

        consumer.Close();
    }


}