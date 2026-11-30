using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;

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
            var foods = await _foodRepository.SearchAsync(request.Search, request.Take, cancellationToken);
            return foods.Select(food => food.ToDto()).ToList();
        }
    }
}
