using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Common.Models;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;
using TaFortin.Shared.Extensions;

namespace TaFortin.Application.Nutrition.Commands.ImportExternalFood
{
    public class ImportExternalFoodCommandHandler : IRequestHandler<ImportExternalFoodCommand, FoodDto>
    {
        private const int MaximumNameLength = 120;

        private readonly IFoodRepository _foodRepository;
        private readonly IOpenFoodFactsService _openFoodFactsService;

        public ImportExternalFoodCommandHandler(IFoodRepository foodRepository, IOpenFoodFactsService openFoodFactsService)
        {
            _foodRepository = foodRepository;
            _openFoodFactsService = openFoodFactsService;
        }

        public async Task<FoodDto> Handle(ImportExternalFoodCommand request, CancellationToken cancellationToken)
        {
            var barcode = request.Barcode.OnlyDigits();

            var existing = await _foodRepository.GetByExternalIdAsync(FoodSource.OpenFoodFacts, barcode, cancellationToken);
            if (existing is not null && existing.Active)
            {
                var existingServings = await _foodRepository.GetServingsAsync(new[] { existing.FoodId }, cancellationToken);
                return existing.ToDto(
                    request.UserId,
                    existingServings.TryGetValue(existing.FoodId, out var found) ? found : Array.Empty<FoodServing>());
            }

            var product = await _openFoodFactsService.GetByBarcodeAsync(barcode, cancellationToken);

            if (product is null)
            {
                throw new NotFoundException("Produto", barcode);
            }

            var food = ToFood(product);
            var servings = ToServings(product);

            await _foodRepository.AddAsync(food, servings, cancellationToken);

            return food.ToDto(request.UserId, servings);
        }

        private static Food ToFood(OpenFoodFactsProduct product)
        {
            var name = string.IsNullOrWhiteSpace(product.Brand)
                ? product.Name.Trim()
                : $"{product.Name.Trim()} ({product.Brand.Trim()})";

            if (name.Length > MaximumNameLength)
            {
                name = name[..MaximumNameLength].TrimEnd();
            }

            return new Food
            {
                Name = name,
                SearchName = name.NormalizeForComparison(),
                Source = FoodSource.OpenFoodFacts,
                ExternalId = product.Code,
                Calories = product.Calories,
                Protein = product.Protein,
                Carbohydrates = product.Carbohydrates,
                Fat = product.Fat
            };
        }

        private static IReadOnlyList<FoodServing> ToServings(OpenFoodFactsProduct product)
        {
            if (product.ServingQuantity is not { } quantity || quantity <= 0 || quantity > 5000)
            {
                return Array.Empty<FoodServing>();
            }

            // O app mostra a medida com os gramas ("1 porção (200 g)"); o texto do rótulo
            // ("200g", "1 pote") repetiria a mesma informação.
            return new[]
            {
                new FoodServing
                {
                    Description = "1 porção",
                    Quantity = Math.Round(quantity, 2)
                }
            };
        }
    }
}
