using System.Globalization;
using System.Text.Json;
using TaFortin.Application.Common.Models;

namespace TaFortin.Infrastructure.ExternalServices.Nutrition
{
    /// <summary>Converte as respostas JSON do Open Food Facts, cujos campos às vezes vêm como texto.</summary>
    public static class OpenFoodFactsMapper
    {
        private const decimal KilojoulesPerKilocalorie = 4.184m;

        /// <summary>Produto de <c>/api/v2/product/{code}</c>; <c>null</c> sem nome ou sem calorias.</summary>
        public static OpenFoodFactsProduct? MapProduct(JsonElement root)
        {
            if (!root.TryGetProperty("product", out var product) || product.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var name = FirstText(product, "product_name_pt", "product_name");
            if (name is null || !product.TryGetProperty("nutriments", out var nutriments) || nutriments.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var calories = Number(nutriments, "energy-kcal_100g")
                ?? Number(nutriments, "energy_100g") / KilojoulesPerKilocalorie;

            if (calories is null || calories < 0 || calories > 900)
            {
                return null;
            }

            var code = FirstText(product, "code") ?? FirstText(root, "code") ?? string.Empty;

            return new OpenFoodFactsProduct
            {
                Code = code,
                Name = name,
                Brand = MapBrand(product),
                Calories = Clamp(calories.Value, 900),
                Protein = Clamp(Number(nutriments, "proteins_100g") ?? 0, 100),
                Carbohydrates = Clamp(Number(nutriments, "carbohydrates_100g") ?? 0, 100),
                Fat = Clamp(Number(nutriments, "fat_100g") ?? 0, 100),
                ServingQuantity = Number(product, "serving_quantity")
            };
        }

        /// <summary>Resultados do search-a-licious (<c>/search</c>); ignora os itens sem nome ou código.</summary>
        public static IReadOnlyList<OpenFoodFactsSearchHit> MapSearch(JsonElement root)
        {
            if (!root.TryGetProperty("hits", out var hits) || hits.ValueKind != JsonValueKind.Array)
            {
                return Array.Empty<OpenFoodFactsSearchHit>();
            }

            var results = new List<OpenFoodFactsSearchHit>();

            foreach (var hit in hits.EnumerateArray())
            {
                var code = FirstText(hit, "code");
                var name = FirstText(hit, "product_name_pt", "product_name");

                if (code is null || name is null)
                {
                    continue;
                }

                results.Add(new OpenFoodFactsSearchHit { Code = code, Name = name, Brand = MapBrand(hit) });
            }

            return results;
        }

        /// <summary>Primeira marca, sem o prefixo de idioma das tags (<c>xx:vigor</c> vira <c>Vigor</c>).</summary>
        private static string? MapBrand(JsonElement element)
        {
            if (!element.TryGetProperty("brands", out var brands))
            {
                return null;
            }

            var first = brands.ValueKind switch
            {
                JsonValueKind.Array => brands.EnumerateArray().Select(item => item.ValueKind == JsonValueKind.String ? item.GetString() : null).FirstOrDefault(),
                JsonValueKind.String => brands.GetString()?.Split(',').FirstOrDefault(),
                _ => null
            };

            if (string.IsNullOrWhiteSpace(first))
            {
                return null;
            }

            var brand = first.Contains(':') ? first[(first.IndexOf(':') + 1)..] : first;
            brand = brand.Replace('-', ' ').Trim();

            return brand.Length == 0 ? null : CultureInfo.GetCultureInfo("pt-BR").TextInfo.ToTitleCase(brand.ToLowerInvariant());
        }

        private static string? FirstText(JsonElement element, params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                {
                    var text = value.GetString()?.Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        return text;
                    }
                }
            }

            return null;
        }

        private static decimal? Number(JsonElement element, string name)
        {
            if (!element.TryGetProperty(name, out var value))
            {
                return null;
            }

            return value.ValueKind switch
            {
                JsonValueKind.Number when value.TryGetDecimal(out var number) => number,
                JsonValueKind.String when decimal.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) => parsed,
                _ => null
            };
        }

        private static decimal Clamp(decimal value, decimal max) => Math.Round(Math.Clamp(value, 0, max), 2);
    }
}
