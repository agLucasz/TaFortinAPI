namespace TaFortin.Domain.Enums
{
    public enum FoodSource
    {
        /// <summary>Catálogo inicial do TaFortin (TACO).</summary>
        Catalog = 1,

        /// <summary>Importado da base colaborativa Open Food Facts.</summary>
        OpenFoodFacts = 2,

        /// <summary>Cadastrado pelo próprio usuário; visível só para ele.</summary>
        User = 3
    }
}
