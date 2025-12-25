using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace StatisticsService.Messaging
{
    public class RabbitConsumer
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitConsumer()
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

            // Очереди от LearningService
            _channel.QueueDeclare(queue: "lesson.completed", durable: false, exclusive: false, autoDelete: false, arguments: null);

            // Очереди от AuthService
            _channel.QueueDeclare(queue: "auth.events", durable: false, exclusive: false, autoDelete: false, arguments: null);
        }

        public void Start()
        {
            // Подписка на очередь lesson.completed
            var lessonConsumer = new EventingBasicConsumer(_channel);
            lessonConsumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"[LearningService] EVENT RECEIVED: {message}");
            };
            _channel.BasicConsume(queue: "lesson.completed", autoAck: true, consumer: lessonConsumer);

            // Подписка на очередь auth.events
            var authConsumer = new EventingBasicConsumer(_channel);
            authConsumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"[AuthService] EVENT RECEIVED: {message}");
            };
            _channel.BasicConsume(queue: "auth.events", autoAck: true, consumer: authConsumer);

            Console.WriteLine("RabbitMQ consumers started. Listening for events...");
        }
    }

}
