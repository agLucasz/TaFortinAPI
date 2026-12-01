using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.DeleteFood
{
    public class DeleteFoodCommandHandler : IRequestHandler<DeleteFoodCommand>
    {
        private readonly IFoodRepository _foodRepository;

        public DeleteFoodCommandHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task Handle(DeleteFoodCommand request, CancellationToken cancellationToken)
        {
            var existing = await _foodRepository.GetByIdsAsync(new[] { request.FoodId }, cancellationToken);

            if (!existing.TryGetValue(request.FoodId, out var food) || !food.Active || food.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Food), request.FoodId);
            }

            await _foodRepository.InactivateAsync(request.FoodId, cancellationToken);
        }
    }
}
