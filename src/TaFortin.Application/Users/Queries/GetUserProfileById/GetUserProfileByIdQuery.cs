using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Queries.GetUserProfileById
{
    public class GetUserProfileByIdQuery : IRequest<UserProfileDto>
    {
        public int UserProfileId { get; set; }
        public GetUserProfileByIdQuery(int userProfileId)
        {
            UserProfileId = userProfileId;
        }

    }
}
