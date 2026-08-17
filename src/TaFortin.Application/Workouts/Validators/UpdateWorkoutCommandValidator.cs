using FluentValidation;
using TaFortin.Application.Workouts.Commands.UpdateWorkout;

namespace TaFortin.Application.Workouts.Validators
{
    public class UpdateWorkoutCommandValidator : AbstractValidator<UpdateWorkoutCommand>
    {
        public UpdateWorkoutCommandValidator()
        {
            RuleFor(x => x.WorkoutId)
                .GreaterThan(0)
                .WithMessage("O treino informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome do treino é obrigatório.")
                .MaximumLength(150)
                .WithMessage("O nome do treino deve ter no máximo 150 caracteres.");

            RuleFor(x => x.Exercises)
                .NotEmpty()
                .WithMessage("O treino deve ter ao menos um exercício.");

            RuleForEach(x => x.Exercises).SetValidator(new CreateWorkoutExerciseItemCommandValidator());
        }
    }
}
