using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutsByUser
{
    public class GetWorkoutsByUserQuery : IRequest<IEnumerable<WorkoutDto>>
    {
        public int UserId { get; set; }
    }
}
