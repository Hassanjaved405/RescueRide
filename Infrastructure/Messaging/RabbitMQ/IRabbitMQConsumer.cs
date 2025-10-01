namespace RescueRide.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMQConsumer
    {
        Task ConsumeAsync<T>(string queueName, Func<T, Task> onMessageReceived);
    }
}
