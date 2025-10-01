using MongoDB.Driver;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Core.Models;
using System.Text;

namespace RescueRide.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _repository;
        private readonly IConfiguration _configuration;

        public LocationService(ILocationRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<List<DriverLocation>> GetAllLocationsAsync()
        {
            return await _repository.GetAllLocationsAsync();
        }

        public async Task InsertLocationAsync(DriverLocation location)
        {
            await _repository.InsertLocationAsync(location);
            PublishToRabbitMQ(location);
        }

        public async Task<UpdateResult> UpdateLocationAsync(DriverLocation location)
        {
            return await _repository.UpdateLocationAsync(location.DriverId, location.Latitude, location.Longitude);
        }

        private void PublishToRabbitMQ(DriverLocation location)
        {
            var rabbitMqConfig = _configuration.GetSection("RabbitMQ");
            var factory = new ConnectionFactory()
            {
                HostName = rabbitMqConfig["HostName"],
                Port = int.Parse(rabbitMqConfig["Port"]),
                UserName = rabbitMqConfig["UserName"],
                Password = rabbitMqConfig["Password"]
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _configuration["RabbitMQ:QueueName"],
                                 durable: true,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var message = JsonConvert.SerializeObject(location);
            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublish(exchange: "",
                                 routingKey: _configuration["RabbitMQ:QueueName"],
                                 basicProperties: null,
                                 body: body);
        }
    }
}
