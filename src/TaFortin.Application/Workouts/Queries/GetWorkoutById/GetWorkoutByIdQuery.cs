using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutById
{
    public class GetWorkoutByIdQuery : IRequest<WorkoutDto>
    {
        public int WorkoutId { get; set; }
        public int UserId { get; set; }

        public GetWorkoutByIdQuery(int workoutId)
        {
            WorkoutId = workoutId;
        }
    }
}
