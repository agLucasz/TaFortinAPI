using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.UpdateUserProfile;

namespace TaFortin.Application.Users.Validators
{
    public class UpdateUserProfileCommandValidator : UserProfileCommandValidatorBase<UpdateUserProfileCommand>
    {
        public UpdateUserProfileCommandValidator(
            IUserProfileRepository userProfileRepository,
            IViaCepService viaCepService)
            : base(userProfileRepository, viaCepService)
        {
            RuleFor(x => x.UserProfileId)
                .GreaterThan(0);

            RuleFor(x => x.UserId)
                .GreaterThan(0);
        }

        protected override int? GetCurrentUserProfileId(UpdateUserProfileCommand command) => command.UserProfileId;
    }
}
