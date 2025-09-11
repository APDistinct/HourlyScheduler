using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace HourlyScheduler
{
    public class RobustAsyncHourlyScheduler
    {
        private Timer? _timer;
        private readonly Func<Task> _asyncAction;
        private readonly ILogger? _logger;
        private readonly SemaphoreSlim _executionGate = new(1, 1);
        private CancellationToken _cancellationToken;
        private readonly TimeSpan period = TimeSpan.FromHours(1); //TimeSpan.FromMinutes(2); // Временно для тестирования
        
        public RobustAsyncHourlyScheduler(Func<Task> asyncAction, ILogger? logger = null)
        {
            _asyncAction = asyncAction;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _cancellationToken = cancellationToken;
            try
            {
                // Выполняем сразу при запуске
                await _asyncAction();
                //_logger?.LogInformation("Начальное выполнение задачи завершено");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ошибка при начальном выполнении задачи");
            }

            // Вычисляем время до следующего часа
            var now = DateTime.Now;
            var nextHour = now.Date.AddHours(now.Hour + 1);
            var delay = nextHour - now;
            //_logger?.LogInformation($"Следующее выполнение через {delay.TotalMinutes:F0} минут");
            _timer = new Timer(ExecuteTask, null, delay, period);

            try
            {
                // Ожидаем сигнал отмены для завершения планировщика
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            catch (TaskCanceledException)
            {
                // Останавливаем планировщик при получении сигнала отмены
                Stop();
            }
        }

        public void Stop()
        {
            _timer?.Dispose();
            _logger?.LogInformation("Планировщик остановлен");
        }

        private async void ExecuteTask(object? state)
        {
            if (_cancellationToken.IsCancellationRequested)
            {
                //_logger?.LogInformation("Отмена запрошена — запуск задачи пропущен");
                return;
            }

            // Не допускаем повторный запуск, если предыдущий ещё выполняется
            if (!_executionGate.Wait(0))
            {
                //_logger?.LogWarning("Предыдущее выполнение ещё не завершено — пропуск текущего запуска");
                return;
            }

            try
            {
                //_logger?.LogInformation($"Начало выполнения задачи в {DateTime.Now:HH:mm:ss}");
                await _asyncAction();
                //_logger?.LogInformation($"Задача успешно выполнена в {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Ошибка при выполнении задачи в {DateTime.UtcNow/*:HH:mm:ss*/}");
            }
            finally
            {
                _executionGate.Release();
            }
        }
    }

}
