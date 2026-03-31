using Microsoft.EntityFrameworkCore;
using OutboxPOC.Data;
using OutboxPOC.Interface;

namespace OutboxPOC.Services
{
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public OutboxProcessor(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var publisher = scope.ServiceProvider.GetRequiredService<EventPublisher>();

                var messages = await db.OutboxMessages
                    .Where(x => x.ProcessedOn == null)
                    .Take(5)
                    .ToListAsync(stoppingToken);

                foreach (var msg in messages)
                {
                    try
                    {
                        await publisher.Publish(msg.Type, msg.Content);
                        msg.ProcessedOn = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        msg.Error = ex.Message;
                    }
                }

                await db.SaveChangesAsync(stoppingToken);

                await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
