using FluentValidation;
using TaFortin.Application.Workouts.Queries.GetWorkoutsByUser;

namespace TaFortin.Application.Workouts.Validators
{
    public class GetWorkoutsByUserQueryValidator : AbstractValidator<GetWorkoutsByUserQuery>
    {
        public GetWorkoutsByUserQueryValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("O número da página deve ser maior que zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("O tamanho da página deve estar entre 1 e 100.");
        }
    }
}
