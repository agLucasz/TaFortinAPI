using FluentValidation;
using TaFortin.Application.Nutrition.Queries.SearchFoods;

namespace TaFortin.Application.Nutrition.Validators
{
    public class SearchFoodsQueryValidator : AbstractValidator<SearchFoodsQuery>
    {
        public SearchFoodsQueryValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Search)
                .MaximumLength(100)
                .WithMessage("A busca deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Take)
                .InclusiveBetween(1, 100)
                .WithMessage("A quantidade de resultados deve estar entre 1 e 100.");
        }
    }
}
