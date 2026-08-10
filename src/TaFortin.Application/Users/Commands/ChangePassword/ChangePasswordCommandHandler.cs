using FluentValidation.Results;
using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using NotFoundException = TaFortin.Application.Common.Exceptions.NotFoundException;
using ValidationException = TaFortin.Application.Common.Exceptions.ValidationException;

namespace TaFortin.Application.Users.Commands.ChangePassword
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public ChangePasswordCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            if (!_passwordHasher.Verify(request.CurrentPassword, user.Password))
            {
                throw new ValidationException(
                [
                    new ValidationFailure(nameof(request.CurrentPassword), "A senha atual está incorreta.")
                ]);
            }

            user.Password = _passwordHasher.Hash(request.NewPassword);

            await _userRepository.UpdateAsync(user, cancellationToken);
        }
    }
}
