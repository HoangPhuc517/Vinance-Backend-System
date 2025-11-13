using ExpenseAssistant.Application.Background;
using Microsoft.Extensions.Hosting;

namespace ExpenseAssistant.Infrastructure.Background
{
    public class BackgroundWorker : BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _serviceProvider;

        public BackgroundWorker(IBackgroundTaskQueue taskQueue, IServiceProvider serviceProvider)
        {
            _taskQueue = taskQueue;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var workItem = await _taskQueue.DequeueAsync(stoppingToken);

                using var scope = _serviceProvider.CreateScope();
                await workItem(stoppingToken);
            }
        }
    }

}
