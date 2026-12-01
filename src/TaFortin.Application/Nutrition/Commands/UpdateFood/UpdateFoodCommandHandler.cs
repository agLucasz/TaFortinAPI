using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.UpdateFood
{
    public class UpdateFoodCommandHandler : IRequestHandler<UpdateFoodCommand, FoodDto>
    {
        private readonly IFoodRepository _foodRepository;

        public UpdateFoodCommandHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task<FoodDto> Handle(UpdateFoodCommand request, CancellationToken cancellationToken)
        {
            var existing = await _foodRepository.GetByIdsAsync(new[] { request.FoodId }, cancellationToken);

            // Só o dono altera; alimentos públicos e de outros usuários respondem como inexistentes.
            if (!existing.TryGetValue(request.FoodId, out var current) || !current.Active || current.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Food), request.FoodId);
            }

            var servings = request.ToServings();
            var updated = await _foodRepository.UpdateAsync(request.ToFood(request.FoodId), servings, cancellationToken);

            if (updated is null)
            {
                throw new NotFoundException(nameof(Food), request.FoodId);
            }

            return updated.ToDto(request.UserId, servings);
        }
    }
}
