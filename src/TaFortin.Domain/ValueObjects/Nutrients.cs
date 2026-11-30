namespace TaFortin.Domain.ValueObjects
{
    /// <summary>Calorias (kcal) e macronutrientes (g) de uma porção ou de um conjunto de porções.</summary>
    public readonly record struct Nutrients(decimal Calories, decimal Protein, decimal Carbohydrates, decimal Fat)
    {
        public static Nutrients Zero => new(0, 0, 0, 0);

        public static Nutrients operator +(Nutrients left, Nutrients right) => new(
            left.Calories + right.Calories,
            left.Protein + right.Protein,
            left.Carbohydrates + right.Carbohydrates,
            left.Fat + right.Fat);

        public static Nutrients Sum(IEnumerable<Nutrients> items) => items.Aggregate(Zero, (total, item) => total + item);
    }
}
