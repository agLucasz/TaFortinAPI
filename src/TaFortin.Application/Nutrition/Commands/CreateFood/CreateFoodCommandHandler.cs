using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.CreateFood
{
    public class CreateFoodCommandHandler : IRequestHandler<CreateFoodCommand, FoodDto>
    {
        private readonly IFoodRepository _foodRepository;
        private readonly IUserRepository _userRepository;

        public CreateFoodCommandHandler(IFoodRepository foodRepository, IUserRepository userRepository)
        {
            _foodRepository = foodRepository;
            _userRepository = userRepository;
        }

        public async Task<FoodDto> Handle(CreateFoodCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var food = request.ToFood();
            var servings = request.ToServings();

            await _foodRepository.AddAsync(food, servings, cancellationToken);

            return food.ToDto(request.UserId, servings);
        }
    }
}
