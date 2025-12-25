using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace LearningService.Messaging
{
    public class RabbitPublisher
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitPublisher()
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: "lesson.completed",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
        }

        public void Publish(object message)
        {
            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(message)
            );

            _channel.BasicPublish(
                exchange: "",
                routingKey: "lesson.completed",
                basicProperties: null,
                body: body
            );
        }
    }

}
