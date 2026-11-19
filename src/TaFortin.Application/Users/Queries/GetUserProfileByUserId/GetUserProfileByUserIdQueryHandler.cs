using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Queries.GetUserProfileByUserId
{
    public class GetUserProfileByUserIdQueryHandler : IRequestHandler<GetUserProfileByUserIdQuery, UserProfileDto>
    {
        private readonly IUserProfileRepository _userProfileRepository;

        public GetUserProfileByUserIdQueryHandler(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }

        public async Task<UserProfileDto> Handle(GetUserProfileByUserIdQuery request, CancellationToken cancellationToken)
        {
            var userProfile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            if (userProfile is null)
            {
                throw new NotFoundException(nameof(UserProfile), request.UserId);
            }

            return new UserProfileDto
            {
                UserProfileId = userProfile.UserProfileId,
                UserId = userProfile.UserId,
                Document = userProfile.Document,
                PhoneNumber = userProfile.PhoneNumber,
                BirthDate = userProfile.BirthDate,
                Height = userProfile.Height,
                CurrentWeight = userProfile.CurrentWeight,
                Address = userProfile.Address,
                Neighborhood = userProfile.Neighborhood,
                ZipCode = userProfile.ZipCode,
                City = userProfile.City,
                State = userProfile.State,
                Gender = userProfile.Gender,
                ActivityLevel = userProfile.ActivityLevel,
                Goal = userProfile.Goal,
                CreatedDate = userProfile.CreatedDate
            };
        }
    }
}
