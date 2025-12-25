using StatisticsService.Messaging;

namespace StatisticsService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var consumer = new RabbitConsumer();
            consumer.Start();

            // Не закрывать приложение
            Console.WriteLine("Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}
