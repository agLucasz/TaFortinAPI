using MediatR;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.Commands.CopyFoodLogs
{
    /// <summary>
    /// Repete em <see cref="ToDate"/> o que foi registrado em <see cref="FromDate"/>: só uma refeição,
    /// quando <see cref="MealType"/> é informado, ou o dia inteiro. Devolve os novos registros
    /// (lista vazia quando não havia nada para copiar).
    /// </summary>
    public class CopyFoodLogsCommand : IRequest<IEnumerable<FoodLogDto>>
    {
        public int UserId { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public MealType? MealType { get; set; }
    }
}
