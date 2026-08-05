using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Commands.DeleteUserProfile
{
    public class DeleteUserProfileCommandHandler : IRequestHandler<DeleteUserProfileCommand>
    {
        private readonly IUserProfileRepository _userProfileRepository;
        public DeleteUserProfileCommandHandler(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }
        public async Task Handle(DeleteUserProfileCommand request, CancellationToken cancellationToken)
        {
            var userProfile = await _userProfileRepository.GetByIdAsync(request.UserProfileId, cancellationToken);
            if (userProfile is null)
            {
                throw new NotFoundException(nameof(UserProfile), request.UserProfileId);
            }
            await _userProfileRepository.DeleteAsync(request.UserProfileId, cancellationToken);
        }
    }
}
