using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Queries.GetUsers
{
    public class GetUsersQuery : IRequest<IEnumerable<UserDto>>
    {
    }
}
