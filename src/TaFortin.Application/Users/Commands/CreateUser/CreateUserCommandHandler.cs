using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = _passwordHasher.Hash(request.Password)
            };

            var created = await _userRepository.CreateAsync(user, cancellationToken);

            return new UserDto
            {
                UserId = created.UserId,
                Name = created.Name,
                Email = created.Email,
                Active = created.Active,
                CreatedDate = created.CreatedDate
            };
        }
    }
}
