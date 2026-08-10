using MediatR;
using Microsoft.Extensions.Logging;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Exercises.Commands.SyncExercisesFromWger
{
    public class SyncExercisesFromWgerCommandHandler : IRequestHandler<SyncExercisesFromWgerCommand, int>
    {
        private const int PageSize = 50;

        private static readonly Dictionary<int, MuscleGroup> CategoryMap = new()
        {
            [8] = MuscleGroup.Arms,
            [9] = MuscleGroup.Legs,
            [10] = MuscleGroup.Abs,
            [11] = MuscleGroup.Chest,
            [12] = MuscleGroup.Back,
            [13] = MuscleGroup.Shoulders,
            [14] = MuscleGroup.Calves,
            [15] = MuscleGroup.Cardio
        };

        private readonly IWgerService _wgerService;
        private readonly IExerciseRepository _exerciseRepository;
        private readonly ILogger<SyncExercisesFromWgerCommandHandler> _logger;

        public SyncExercisesFromWgerCommandHandler(
            IWgerService wgerService,
            IExerciseRepository exerciseRepository,
            ILogger<SyncExercisesFromWgerCommandHandler> logger)
        {
            _wgerService = wgerService;
            _exerciseRepository = exerciseRepository;
            _logger = logger;
        }

        public async Task<int> Handle(SyncExercisesFromWgerCommand request, CancellationToken cancellationToken)
        {
            var synced = 0;
            var offset = 0;
            bool hasMore;

            do
            {
                var page = await _wgerService.GetExercisesAsync(PageSize, offset, cancellationToken);

                foreach (var wgerExercise in page.Exercises)
                {
                    if (string.IsNullOrWhiteSpace(wgerExercise.Name))
                    {
                        continue;
                    }

                    if (!CategoryMap.TryGetValue(wgerExercise.CategoryId, out var muscleGroup))
                    {
                        _logger.LogWarning(
                            "Categoria WGER desconhecida (id={CategoryId}, nome={CategoryName}) no exercício {ExternalId}. Ignorado.",
                            wgerExercise.CategoryId,
                            wgerExercise.CategoryName,
                            wgerExercise.ExternalId);
                        continue;
                    }

                    var externalId = wgerExercise.ExternalId.ToString();
                    var existing = await _exerciseRepository.GetByExternalIdAsync(externalId, ExerciseSource.Wger, cancellationToken);

                    if (existing is null)
                    {
                        await _exerciseRepository.AddAsync(new Exercise
                        {
                            ExternalId = externalId,
                            Source = ExerciseSource.Wger,
                            Name = wgerExercise.Name,
                            Description = wgerExercise.Description,
                            MuscleGroup = muscleGroup,
                            LastSyncedDate = DateTime.UtcNow
                        }, cancellationToken);
                    }
                    else
                    {
                        existing.Name = wgerExercise.Name;
                        existing.Description = wgerExercise.Description;
                        existing.MuscleGroup = muscleGroup;
                        existing.LastSyncedDate = DateTime.UtcNow;

                        await _exerciseRepository.UpdateAsync(existing, cancellationToken);
                    }

                    synced++;
                }

                hasMore = page.HasMore;
                offset += PageSize;
            } while (hasMore);

            await _exerciseRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sincronização de exercícios do WGER concluída: {Synced} exercícios processados.", synced);

            return synced;
        }
    }
}
