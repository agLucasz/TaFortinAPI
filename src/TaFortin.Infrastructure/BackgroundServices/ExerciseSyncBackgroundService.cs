using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TaFortin.Application.Exercises.Commands.SyncExercisesFromWger;

namespace TaFortin.Infrastructure.BackgroundServices
{
    public class ExerciseSyncBackgroundService : BackgroundService
    {
        private static readonly TimeSpan SyncInterval = TimeSpan.FromHours(24);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExerciseSyncBackgroundService> _logger;

        public ExerciseSyncBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ExerciseSyncBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(SyncInterval);
            do
            {
                await RunSyncAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task RunSyncAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            try
            {
                var synced = await mediator.Send(new SyncExercisesFromWgerCommand(), stoppingToken);
                _logger.LogInformation("Sync automático do WGER concluído: {Synced} exercícios sincronizados.", synced);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Falha no sync automático do WGER. Vai tentar de novo no próximo ciclo.");
            }
        }
    }
}
