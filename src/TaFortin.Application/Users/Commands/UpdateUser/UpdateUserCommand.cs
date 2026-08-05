using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<UserDto>, IUserCommand
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
