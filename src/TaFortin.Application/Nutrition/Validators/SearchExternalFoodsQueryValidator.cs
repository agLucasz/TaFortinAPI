using FluentValidation;
using TaFortin.Application.Nutrition.Queries.SearchExternalFoods;

namespace TaFortin.Application.Nutrition.Validators
{
    public class SearchExternalFoodsQueryValidator : AbstractValidator<SearchExternalFoodsQuery>
    {
        public SearchExternalFoodsQueryValidator()
        {
            RuleFor(x => x.Search)
                .Must(search => search.Trim().Length >= 3)
                .WithMessage("Digite ao menos 3 letras para buscar no Open Food Facts.")
                .MaximumLength(100)
                .WithMessage("A busca deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Take)
                .InclusiveBetween(1, 50)
                .WithMessage("A quantidade de resultados deve estar entre 1 e 50.");
        }
    }
}
