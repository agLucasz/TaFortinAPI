using TaFortin.Domain.Entities;
using TaFortin.Shared.Extensions;

namespace TaFortin.Infrastructure.Persistence.Seeds
{
    /// <summary>
    /// Catálogo inicial de alimentos comuns no Brasil, com valores por 100 g baseados na
    /// Tabela Brasileira de Composição de Alimentos (TACO). Os ids são fixos para que a
    /// migration seja estável; novos alimentos devem continuar a numeração.
    /// </summary>
    public static class FoodSeed
    {
        private static readonly DateTime SeedDate = new(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc);

        public static IReadOnlyList<Food> Foods { get; } = new[]
        {
            // Cereais, massas e tubérculos
            Create(1, "Arroz branco cozido", 128m, 2.5m, 28.1m, 0.2m),
            Create(2, "Arroz integral cozido", 124m, 2.6m, 25.8m, 1.0m),
            Create(3, "Macarrão cozido", 158m, 5.8m, 30.9m, 0.9m),
            Create(4, "Batata inglesa cozida", 52m, 1.2m, 11.9m, 0.1m),
            Create(5, "Batata-doce cozida", 77m, 0.6m, 18.4m, 0.1m),
            Create(6, "Mandioca cozida", 125m, 0.6m, 30.1m, 0.3m),
            Create(7, "Cuscuz de milho cozido", 113m, 2.2m, 25.3m, 0.7m),
            Create(8, "Pão francês", 300m, 8.0m, 58.6m, 3.1m),
            Create(9, "Pão de forma integral", 253m, 9.4m, 49.9m, 3.7m),
            Create(10, "Aveia em flocos", 394m, 13.9m, 66.6m, 8.5m),
            Create(11, "Goma de tapioca", 240m, 0.0m, 60.0m, 0.0m),
            Create(12, "Granola", 420m, 10.0m, 66.0m, 13.0m),
            Create(13, "Pão de queijo", 363m, 5.1m, 34.2m, 24.6m),

            // Leguminosas
            Create(14, "Feijão carioca cozido", 76m, 4.8m, 13.6m, 0.5m),
            Create(15, "Feijão preto cozido", 77m, 4.5m, 14.0m, 0.5m),
            Create(16, "Lentilha cozida", 93m, 6.3m, 16.3m, 0.5m),
            Create(17, "Grão-de-bico cozido", 164m, 8.9m, 27.4m, 2.6m),

            // Carnes, peixes e ovos
            Create(18, "Peito de frango grelhado", 159m, 32.0m, 0.0m, 2.5m),
            Create(19, "Coxa de frango assada", 215m, 28.5m, 0.0m, 11.2m),
            Create(20, "Patinho bovino grelhado", 219m, 35.9m, 0.0m, 7.3m),
            Create(21, "Carne moída refogada", 212m, 26.7m, 0.0m, 10.9m),
            Create(22, "Filé de tilápia grelhado", 128m, 26.2m, 0.0m, 2.7m),
            Create(23, "Salmão grelhado", 229m, 23.9m, 0.0m, 14.0m),
            Create(24, "Atum em lata (em água)", 116m, 25.5m, 0.0m, 0.8m),
            Create(25, "Lombo suíno assado", 210m, 35.7m, 0.0m, 6.4m),
            Create(26, "Ovo de galinha cozido", 146m, 13.3m, 0.6m, 9.5m),
            Create(27, "Clara de ovo cozida", 52m, 10.9m, 0.7m, 0.2m),

            // Leite e derivados
            Create(28, "Leite integral", 61m, 3.2m, 4.7m, 3.3m),
            Create(29, "Leite desnatado", 35m, 3.4m, 4.9m, 0.1m),
            Create(30, "Iogurte natural", 51m, 4.1m, 1.9m, 3.0m),
            Create(31, "Queijo minas frescal", 264m, 17.4m, 3.2m, 20.2m),
            Create(32, "Queijo muçarela", 330m, 22.6m, 3.0m, 25.2m),
            Create(33, "Requeijão cremoso", 257m, 9.6m, 2.4m, 23.4m),
            Create(34, "Whey protein (pó)", 400m, 80.0m, 8.0m, 6.0m),

            // Frutas
            Create(35, "Banana prata", 98m, 1.3m, 26.0m, 0.1m),
            Create(36, "Maçã", 56m, 0.3m, 15.2m, 0.1m),
            Create(37, "Mamão papaia", 40m, 0.5m, 10.4m, 0.1m),
            Create(38, "Laranja", 37m, 1.0m, 8.9m, 0.1m),
            Create(39, "Morango", 30m, 0.9m, 6.8m, 0.3m),
            Create(40, "Abacate", 96m, 1.2m, 6.0m, 8.4m),
            Create(41, "Manga", 64m, 0.4m, 16.7m, 0.3m),
            Create(42, "Uva", 53m, 0.7m, 13.6m, 0.2m),

            // Verduras e legumes
            Create(43, "Alface", 11m, 1.3m, 1.7m, 0.2m),
            Create(44, "Tomate", 15m, 1.1m, 3.1m, 0.2m),
            Create(45, "Brócolis cozido", 25m, 2.1m, 4.4m, 0.5m),
            Create(46, "Cenoura crua", 34m, 1.3m, 7.7m, 0.2m),
            Create(47, "Abobrinha cozida", 15m, 1.1m, 3.0m, 0.2m),
            Create(48, "Pepino", 10m, 0.9m, 2.0m, 0.1m),

            // Gorduras, oleaginosas e outros
            Create(49, "Azeite de oliva", 884m, 0.0m, 0.0m, 100.0m),
            Create(50, "Manteiga", 726m, 0.4m, 0.1m, 82.4m),
            Create(51, "Pasta de amendoim", 589m, 25.0m, 20.0m, 50.0m),
            Create(52, "Amendoim torrado", 606m, 22.5m, 18.7m, 54.0m),
            Create(53, "Castanha-do-pará", 643m, 14.5m, 15.1m, 63.5m),
            Create(54, "Mel", 309m, 0.0m, 84.0m, 0.0m),
            Create(55, "Açúcar refinado", 387m, 0.3m, 99.5m, 0.0m),
            Create(56, "Chocolate amargo 70%", 598m, 7.8m, 45.9m, 42.6m),
            Create(57, "Café sem açúcar", 9m, 0.7m, 1.5m, 0.1m)
        };

        private static Food Create(int id, string name, decimal calories, decimal protein, decimal carbohydrates, decimal fat)
        {
            return new Food
            {
                FoodId = id,
                Name = name,
                SearchName = name.NormalizeForComparison(),
                Calories = calories,
                Protein = protein,
                Carbohydrates = carbohydrates,
                Fat = fat,
                Active = true,
                CreatedDate = SeedDate
            };
        }
    }
}
