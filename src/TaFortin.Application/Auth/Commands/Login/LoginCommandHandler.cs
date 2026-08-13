using MediatR;
using TaFortin.Application.Auth.DTOs;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;

namespace TaFortin.Application.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private const string InvalidCredentialsMessage = "Email ou senha inválidos.";
        private const string TimingAttackDummyHash = "$2a$12$smpKB7/Z/tlBjmXL5FUrReLWy049sN/vNiZBpcLhb3mQoDq22wvSC";

        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

            var passwordMatches = _passwordHasher.Verify(request.Password, user?.Password ?? TimingAttackDummyHash);

            if (user is null || !passwordMatches || !user.Active)
            {
                throw new UnauthorizedException(InvalidCredentialsMessage);
            }

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);

            return new AuthResponseDto
            {
                AccessToken = accessToken.Token,
                ExpiresAt = accessToken.ExpiresAt,
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Plan = user.Plan.ToString()
            };
        }
    }
}
