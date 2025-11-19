using ExpenseAssistant.Application.Background;
using Microsoft.Extensions.Hosting;

namespace ExpenseAssistant.Infrastructure.Background
{
    public class BackgroundWorker : BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;

        public BackgroundWorker(IBackgroundTaskQueue taskQueue)
        {
            _taskQueue = taskQueue;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var workItem = await _taskQueue.DequeueAsync(stoppingToken);

                try
                {
                    await workItem(stoppingToken);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
            }
        }
    }

}
