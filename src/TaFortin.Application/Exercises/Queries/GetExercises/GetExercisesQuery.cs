using MediatR;
using TaFortin.Application.Exercises.DTOs;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Exercises.Queries.GetExercises
{
    public class GetExercisesQuery : IRequest<IEnumerable<ExerciseDto>>
    {
        public MuscleGroup? MuscleGroup { get; set; }
    }
}
