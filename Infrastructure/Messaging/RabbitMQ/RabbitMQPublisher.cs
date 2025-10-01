using RabbitMQ.Client;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace RescueRide.Infrastructure.Messaging.RabbitMQ
{
    public class RabbitMQPublisher<T> : IRabbitMQPublisher<T>
    {
        private readonly ConnectionFactory _factory;

        public RabbitMQPublisher(IConfiguration configuration)
        {
            var rabbitMQConfig = configuration.GetSection("RabbitMQ");

            _factory = new ConnectionFactory
            {
                HostName = rabbitMQConfig["HostName"],
                Port = int.Parse(rabbitMQConfig["Port"] ?? "5672"),
                UserName = rabbitMQConfig["UserName"],
                Password = rabbitMQConfig["Password"],
            };
        }

        public async Task PublishAsync(T message, string queueName)
        {
            using var connection = _factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var jsonMessage = JsonConvert.SerializeObject(message);
            var body = Encoding.UTF8.GetBytes(jsonMessage);

            channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);

            await Task.CompletedTask; // Simulating async for extensibility
        }
    }
}
