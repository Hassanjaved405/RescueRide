namespace RescueRide.Infrastructure.Messaging.RabbitMQ
{
    public interface IRabbitMQPublisher<T>
    {
        Task PublishAsync(T message, string queueName);
    }
}
