using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Commands.CreateUserProfile
{
    public class CreateUserProfileCommandHandler : IRequestHandler<CreateUserProfileCommand, UserProfileDto>
    {
        private readonly IUserProfileRepository _userProfileRepository;
        private readonly IUserRepository _userRepository;
        public CreateUserProfileCommandHandler(IUserProfileRepository userProfileRepository, IUserRepository userRepository)
        {
            _userProfileRepository = userProfileRepository;
            _userRepository = userRepository;
        }

        public async Task<UserProfileDto> Handle(CreateUserProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var userProfile = new UserProfile
            {
                UserId = request.UserId,
                Document = request.Document,
                PhoneNumber = request.PhoneNumber,
                BirthDate = request.BirthDate,
                Height = request.Height,
                CurrentWeight = request.CurrentWeight,
                Address = request.Address,
                Neighborhood = request.Neighborhood,
                ZipCode = request.ZipCode,
                City = request.City,
                State = request.State,
                Gender = request.Gender,
                ActivityLevel = request.ActivityLevel,
                Goal = request.Goal
            };

            var created = await _userProfileRepository.CreateAsync(userProfile, cancellationToken);

            return new UserProfileDto
            {
                UserProfileId = created.UserProfileId,
                UserId = created.UserId,
                Document = created.Document,
                PhoneNumber = created.PhoneNumber,
                BirthDate = created.BirthDate,
                Height = created.Height,
                CurrentWeight = created.CurrentWeight,
                Address = created.Address,
                Neighborhood = created.Neighborhood,
                ZipCode = created.ZipCode,
                City = created.City,
                State = created.State,
                Gender = created.Gender,
                ActivityLevel = created.ActivityLevel,
                Goal = created.Goal,
                CreatedDate = created.CreatedDate
            };
        }
    }
}