using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Queries.GetUsersProfile
{
    public class GetUsersProfileQuery : IRequest<IEnumerable<UserProfileDto>>
    {
    }
}
