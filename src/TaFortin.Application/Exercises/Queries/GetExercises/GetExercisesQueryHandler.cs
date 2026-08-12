using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Exercises.DTOs;

namespace TaFortin.Application.Exercises.Queries.GetExercises
{
    public class GetExercisesQueryHandler : IRequestHandler<GetExercisesQuery, IEnumerable<ExerciseDto>>
    {
        private readonly IExerciseRepository _exerciseRepository;
        public GetExercisesQueryHandler(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task<IEnumerable<ExerciseDto>> Handle(GetExercisesQuery request, CancellationToken cancellationToken)
        {
            var exercises = await _exerciseRepository.GetAllAsync(request.MuscleGroup, cancellationToken);

            return exercises.Select(exercise => new ExerciseDto
            {
                ExerciseId = exercise.ExerciseId,
                Name = exercise.Name,
                Description = exercise.Description,
                MuscleGroup = exercise.MuscleGroup,
                GifUrl = exercise.GifUrl
            });
        }
    }
}
