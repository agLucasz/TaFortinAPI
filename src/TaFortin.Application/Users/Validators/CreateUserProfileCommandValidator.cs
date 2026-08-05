using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.CreateUserProfile;

namespace TaFortin.Application.Users.Validators
{
    public class CreateUserProfileCommandValidator : UserProfileCommandValidatorBase<CreateUserProfileCommand>
    {
        public CreateUserProfileCommandValidator(IUserProfileRepository userProfileRepository)
            : base(userProfileRepository)
        {
        }

        protected override int? GetCurrentUserProfileId(CreateUserProfileCommand command) => null;
    }
}
