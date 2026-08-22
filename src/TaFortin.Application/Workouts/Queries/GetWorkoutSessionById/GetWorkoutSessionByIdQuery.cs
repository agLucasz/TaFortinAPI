using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutSessionById
{
    public class GetWorkoutSessionByIdQuery : IRequest<WorkoutSessionDto>
    {
        public int WorkoutSessionId { get; set; }
        public int UserId { get; set; }

        public GetWorkoutSessionByIdQuery(int workoutSessionId)
        {
            WorkoutSessionId = workoutSessionId;
        }
    }
}
