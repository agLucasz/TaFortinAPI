using MediatR;
using TaFortin.Application.Users.DTOs;

namespace TaFortin.Application.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<UserDto>, IUserCommand
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
