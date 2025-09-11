using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace HourlyScheduler
{
    public sealed class ConsoleLogger : ILogger
    {
        public IDisposable BeginScope<TState>(TState state) => default!;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? ex, Func<TState, Exception?, string> formatter)
            => Console.WriteLine($"{DateTime.Now:HH:mm:ss} [{logLevel}] {formatter(state, ex)}");
    }
    public class HourlySchedulerTest
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            //Console.WriteLine("Hello, World!");
            var logger = new ConsoleLogger();

            // Создаем три отдельных экземпляра планировщика
            var scheduler1 = new RobustAsyncHourlyScheduler(async () => await Test1Async(), logger);
            var scheduler2 = new RobustAsyncHourlyScheduler(async () => await Test2Async(), logger);
            var scheduler3 = new RobustAsyncHourlyScheduler(async () => await Test3Async(), logger);

            // Запускаем все три планировщика параллельно
            var tasks = new[]
            {
                scheduler1.StartAsync(cancellationToken),
                scheduler2.StartAsync(cancellationToken),
                scheduler3.StartAsync(cancellationToken)
            };

            // Ждем завершения всех планировщиков
            await Task.WhenAll(tasks);
        }
        private async Task Test1Async()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Запуск задачи 1 - обработка данных");
            await Task.Delay(TimeSpan.FromSeconds(30)); // Имитация работы
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Задача 1 завершена - данные обработаны");
        }
        
        private async Task Test2Async()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Запуск задачи 2 - отправка уведомлений");
            await Task.Delay(TimeSpan.FromSeconds(45)); // Имитация работы
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Задача 2 завершена - уведомления отправлены");
        }
        
        private async Task Test3Async()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Запуск задачи 3 - создание отчетов");
            await Task.Delay(TimeSpan.FromSeconds(60)); // Имитация работы
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Задача 3 завершена - отчеты созданы");
        }
    }
}
