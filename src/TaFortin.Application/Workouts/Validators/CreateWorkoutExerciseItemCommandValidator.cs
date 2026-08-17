using FluentValidation;
using TaFortin.Application.Workouts.Commands.CreateWorkout;

namespace TaFortin.Application.Workouts.Validators
{
    public class CreateWorkoutExerciseItemCommandValidator : AbstractValidator<CreateWorkoutExerciseItemCommand>
    {
        public CreateWorkoutExerciseItemCommandValidator()
        {
            RuleFor(x => x.ExerciseId)
                .GreaterThan(0)
                .WithMessage("O exercício informado é inválido.");

            RuleFor(x => x.Sequence)
                .GreaterThanOrEqualTo(0)
                .WithMessage("A sequência do exercício não pode ser negativa.");

            RuleFor(x => x.Sets)
                .NotEmpty()
                .WithMessage("O exercício deve ter ao menos uma série.");

            RuleForEach(x => x.Sets).SetValidator(new CreateWorkoutSetItemCommandValidator());
        }
    }
}
