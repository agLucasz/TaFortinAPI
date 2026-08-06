using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Queries.GetUsersProfile
{
    public class GetUsersProfileQueryHandler : IRequestHandler<GetUsersProfileQuery, IEnumerable<UserProfileDto>>
    {
        private readonly IUserProfileRepository _userProfileRepository;
        public GetUsersProfileQueryHandler(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }
        public async Task<IEnumerable<UserProfileDto>> Handle(GetUsersProfileQuery request, CancellationToken cancellationToken)
        {
            var userProfiles = await _userProfileRepository.GetAllAsync(cancellationToken);

            return userProfiles.Select(userProfile => new UserProfileDto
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
                City = userProfile.City,
                State = userProfile.State,
                ZipCode = userProfile.ZipCode,
                Gender = userProfile.Gender,
                ActivityLevel = userProfile.ActivityLevel,
                Goal = userProfile.Goal,
                CreatedDate = userProfile.CreatedDate
            });
        }
    }
}
