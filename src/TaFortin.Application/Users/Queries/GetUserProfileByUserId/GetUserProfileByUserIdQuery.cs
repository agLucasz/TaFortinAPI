using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Queries.GetUserProfileByUserId
{
    public class GetUserProfileByUserIdQuery : IRequest<UserProfileDto>
    {
        public int UserId { get; set; }

        public GetUserProfileByUserIdQuery(int userId)
        {
            UserId = userId;
        }
    }
}
