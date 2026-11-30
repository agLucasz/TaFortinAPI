using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.GetDailyNutritionSummary
{
    /// <summary>Resumo do dia: metas, o que foi consumido e as refeições (planejado x registrado).</summary>
    public class GetDailyNutritionSummaryQuery : IRequest<DailyNutritionSummaryDto>
    {
        public int UserId { get; set; }

        /// <summary>Dia no calendário do usuário (o app envia a data local).</summary>
        public DateOnly Date { get; set; }
    }
}
