using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.UpdateFoodLog
{
    public class UpdateFoodLogCommandHandler : IRequestHandler<UpdateFoodLogCommand, FoodLogDto>
    {
        private readonly IFoodLogRepository _foodLogRepository;
        private readonly IFoodRepository _foodRepository;

        public UpdateFoodLogCommandHandler(IFoodLogRepository foodLogRepository, IFoodRepository foodRepository)
        {
            _foodLogRepository = foodLogRepository;
            _foodRepository = foodRepository;
        }

        public async Task<FoodLogDto> Handle(UpdateFoodLogCommand request, CancellationToken cancellationToken)
        {
            var existing = await _foodLogRepository.GetByIdAsync(request.FoodLogId, cancellationToken);

            if (existing is null || existing.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(FoodLog), request.FoodLogId);
            }

            existing.Quantity = request.Quantity;
            existing.MealType = request.MealType;

            var updated = await _foodLogRepository.UpdateAsync(existing, cancellationToken);

            if (updated is null)
            {
                throw new NotFoundException(nameof(FoodLog), request.FoodLogId);
            }

            var foods = await _foodRepository.GetByIdsAsync(new[] { updated.FoodId }, cancellationToken);

            return updated.ToDto(foods);
        }
    }
}
