using MediatR;

namespace TaFortin.Application.Users.Commands.DeleteUserProfile
{
    public class DeleteUserProfileCommand : IRequest
    {
        public int UserProfileId { get; set; }
    }
}
