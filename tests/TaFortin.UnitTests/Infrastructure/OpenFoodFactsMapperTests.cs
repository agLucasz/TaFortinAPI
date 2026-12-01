using System.Text.Json;
using TaFortin.Infrastructure.ExternalServices.Nutrition;

namespace TaFortin.UnitTests.Infrastructure
{
    public class OpenFoodFactsMapperTests
    {
        [Fact]
        public void MapProduct_RespostaReal_LeNutrientesPor100gEPorcao()
        {
            // Recorte da resposta de /api/v2/product/7891000100103.
            using var document = JsonDocument.Parse("""
                {
                  "code": "7891000100103",
                  "product": {
                    "brands": "Nestlé, Moça",
                    "code": "7891000100103",
                    "product_name": "Leite condensado",
                    "nutriments": {
                      "carbohydrates_100g": 55,
                      "energy-kcal_100g": 325,
                      "fat_100g": 8,
                      "proteins_100g": 7
                    },
                    "serving_quantity": "20",
                    "serving_size": "20 g"
                  },
                  "status": 1
                }
                """);

            var product = OpenFoodFactsMapper.MapProduct(document.RootElement);

            Assert.NotNull(product);
            Assert.Equal("7891000100103", product.Code);
            Assert.Equal("Leite condensado", product.Name);
            Assert.Equal("Nestlé", product.Brand);
            Assert.Equal(325m, product.Calories);
            Assert.Equal(7m, product.Protein);
            Assert.Equal(55m, product.Carbohydrates);
            Assert.Equal(8m, product.Fat);
            Assert.Equal(20m, product.ServingQuantity);
        }

        [Fact]
        public void MapProduct_SoEnergiaEmKj_ConverteParaKcal()
        {
            using var document = JsonDocument.Parse("""
                { "product": { "product_name_pt": "Biscoito", "nutriments": { "energy_100g": 1883 } } }
                """);

            var product = OpenFoodFactsMapper.MapProduct(document.RootElement);

            Assert.NotNull(product);
            Assert.Equal("Biscoito", product.Name);
            Assert.Equal(450.05m, product.Calories);
        }

        [Fact]
        public void MapProduct_SemTabelaNutricional_RetornaNulo()
        {
            using var document = JsonDocument.Parse("""
                { "product": { "product_name": "Água mineral", "nutriments": {} } }
                """);

            Assert.Null(OpenFoodFactsMapper.MapProduct(document.RootElement));
        }

        [Fact]
        public void MapSearch_RespostaDoSearchALicious_NormalizaMarcaEIgnoraItensSemNome()
        {
            using var document = JsonDocument.Parse("""
                {
                  "hits": [
                    { "code": "7891999009739", "brands": ["xx:vigor"], "product_name": "Iogurte Grego Flocos Vigor Pote 100g" },
                    { "code": "7891999009722", "brands": ["xx:itambe-nolac"] , "product_name": "Iogurte Zero Lactose" },
                    { "code": "123", "brands": ["xx:sem-nome"] }
                  ],
                  "count": 3
                }
                """);

            var hits = OpenFoodFactsMapper.MapSearch(document.RootElement);

            Assert.Equal(2, hits.Count);
            Assert.Equal("Vigor", hits[0].Brand);
            Assert.Equal("Itambe Nolac", hits[1].Brand);
            Assert.Equal("Iogurte Zero Lactose", hits[1].Name);
        }
    }
}
