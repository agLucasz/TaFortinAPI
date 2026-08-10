using TaFortin.Application.Common.Models;

namespace TaFortin.Application.Common.Interfaces
{
    public record WgerExercisePage(IReadOnlyList<WgerExercise> Exercises, bool HasMore);
    public interface IWgerService
    {
        Task<WgerExercisePage> GetExercisesAsync
            (int limit, int offset, CancellationToken cancellationToken = default);
    }
}
