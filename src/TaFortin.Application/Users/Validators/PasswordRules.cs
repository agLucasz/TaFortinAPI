using FluentValidation;

namespace TaFortin.Application.Users.Validators
{
    public static class PasswordRules
    {
        public const int MinimumLength = 8;
        public const int MaximumLength = 72;

        public static IRuleBuilderOptions<T, string> ValidPassword<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .WithMessage("A senha é obrigatória.")
                .MinimumLength(MinimumLength)
                .WithMessage($"A senha deve conter no mínimo {MinimumLength} caracteres.")
                .MaximumLength(MaximumLength)
                .WithMessage($"A senha deve conter no máximo {MaximumLength} caracteres.")
                .Matches("[A-Z]")
                .WithMessage("A senha deve conter ao menos uma letra maiúscula.")
                .Matches("[0-9]")
                .WithMessage("A senha deve conter ao menos um número.")
                .Matches("[^a-zA-Z0-9]")
                .WithMessage("A senha deve conter ao menos um caractere especial.");
        }
    }
}
