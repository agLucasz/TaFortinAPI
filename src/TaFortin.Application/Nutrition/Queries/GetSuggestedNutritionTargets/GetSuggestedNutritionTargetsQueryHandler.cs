using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Services;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Queries.GetSuggestedNutritionTargets
{
    public class GetSuggestedNutritionTargetsQueryHandler : IRequestHandler<GetSuggestedNutritionTargetsQuery, NutritionTargetsDto>
    {
        private readonly IUserProfileRepository _userProfileRepository;

        public GetSuggestedNutritionTargetsQueryHandler(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }

        public async Task<NutritionTargetsDto> Handle(GetSuggestedNutritionTargetsQuery request, CancellationToken cancellationToken)
        {
            var userProfile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken);

            if (userProfile is null)
            {
                throw new NotFoundException(nameof(UserProfile), request.UserId);
            }

            return NutritionTargetsCalculator.Suggest(userProfile, DateOnly.FromDateTime(DateTime.UtcNow));
        }
    }
}
