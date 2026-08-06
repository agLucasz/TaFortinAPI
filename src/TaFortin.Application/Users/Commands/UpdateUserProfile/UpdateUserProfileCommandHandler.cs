using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Commands.UpdateUserProfile
{
    public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, UserProfileDto>
    {
        private readonly IUserProfileRepository _userProfileRepository;
        private readonly IUserRepository _userRepository;

        public UpdateUserProfileCommandHandler(IUserProfileRepository userProfileRepository, IUserRepository userRepository)
        {
            _userProfileRepository = userProfileRepository;
            _userRepository = userRepository;
        }
        public async Task<UserProfileDto> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var userProfile = await _userProfileRepository.GetByIdAsync(request.UserProfileId, cancellationToken);
            if (userProfile == null || userProfile.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(UserProfile), request.UserProfileId);
            }

            userProfile.Document = request.Document;
            userProfile.PhoneNumber = request.PhoneNumber;
            userProfile.BirthDate = request.BirthDate;
            userProfile.Height = request.Height;
            userProfile.CurrentWeight = request.CurrentWeight;
            userProfile.Address = request.Address;
            userProfile.Neighborhood = request.Neighborhood;
            userProfile.ZipCode = request.ZipCode;
            userProfile.City = request.City;
            userProfile.State = request.State;
            userProfile.Gender = request.Gender;
            userProfile.ActivityLevel = request.ActivityLevel;
            userProfile.Goal = request.Goal;

            await _userProfileRepository.UpdateAsync(userProfile, cancellationToken);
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
