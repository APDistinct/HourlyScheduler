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

            // Использование
            var asyncScheduler = new RobustAsyncHourlyScheduler(async () =>
            {
                Console.WriteLine($"Асинхронная задача выполнена в {DateTime.Now:HH:mm:ss}");
                await Task.Delay(TimeSpan.FromMinutes(1));
            }, logger);

            await asyncScheduler.StartAsync(cancellationToken);
        }
    }
}
