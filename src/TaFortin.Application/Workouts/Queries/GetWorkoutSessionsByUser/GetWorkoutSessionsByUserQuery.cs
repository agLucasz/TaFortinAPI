using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutSessionsByUser
{
    public class GetWorkoutSessionsByUserQuery : IRequest<IEnumerable<WorkoutSessionDto>>
    {
        public int UserId { get; set; }
    }
}
