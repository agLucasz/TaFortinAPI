using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.CopyFoodLogs
{
    public class CopyFoodLogsCommandHandler : IRequestHandler<CopyFoodLogsCommand, IEnumerable<FoodLogDto>>
    {
        private readonly IFoodLogRepository _foodLogRepository;
        private readonly IFoodRepository _foodRepository;

        public CopyFoodLogsCommandHandler(IFoodLogRepository foodLogRepository, IFoodRepository foodRepository)
        {
            _foodLogRepository = foodLogRepository;
            _foodRepository = foodRepository;
        }

        public async Task<IEnumerable<FoodLogDto>> Handle(CopyFoodLogsCommand request, CancellationToken cancellationToken)
        {
            var source = (await _foodLogRepository.GetByUserAndDateAsync(request.UserId, request.FromDate, cancellationToken))
                .Where(log => request.MealType is null || log.MealType == request.MealType)
                .ToList();

            var foods = await _foodRepository.GetByIdsAsync(source.Select(log => log.FoodId).Distinct(), cancellationToken);

            // Alimentos excluídos depois do registro original não são copiados.
            var copies = source
                .Where(log => foods.TryGetValue(log.FoodId, out var food) && food.IsAvailableTo(request.UserId))
                .Select(log => new FoodLog
                {
                    UserId = request.UserId,
                    FoodId = log.FoodId,
                    MealType = log.MealType,
                    Quantity = log.Quantity,
                    Date = request.ToDate
                })
                .ToList();

            if (copies.Count == 0)
            {
                return Array.Empty<FoodLogDto>();
            }

            await _foodLogRepository.AddRangeAsync(copies, cancellationToken);

            return copies.Select(log => log.ToDto(foods)).ToList();
        }
    }
}
