using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Queries.SearchFoods
{
    public class SearchFoodsQueryHandler : IRequestHandler<SearchFoodsQuery, IEnumerable<FoodDto>>
    {
        private readonly IFoodRepository _foodRepository;

        public SearchFoodsQueryHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task<IEnumerable<FoodDto>> Handle(SearchFoodsQuery request, CancellationToken cancellationToken)
        {
            var foods = await _foodRepository.SearchAsync(request.UserId, request.Search, request.OnlyMine, request.Take, cancellationToken);
            var servings = await _foodRepository.GetServingsAsync(foods.Select(food => food.FoodId), cancellationToken);

            return foods
                .Select(food => food.ToDto(
                    request.UserId,
                    servings.TryGetValue(food.FoodId, out var foodServings) ? foodServings : Array.Empty<FoodServing>()))
                .ToList();
        }
    }
}
