using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaFortin.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNutritionEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    FoodId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    SearchName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Calories = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    Protein = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    Carbohydrates = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    Fat = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.FoodId);
                });

            migrationBuilder.CreateTable(
                name: "MealPlans",
                columns: table => new
                {
                    MealPlanId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CalorieTarget = table.Column<int>(type: "integer", nullable: false),
                    ProteinTarget = table.Column<int>(type: "integer", nullable: false),
                    CarbohydrateTarget = table.Column<int>(type: "integer", nullable: false),
                    FatTarget = table.Column<int>(type: "integer", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlans", x => x.MealPlanId);
                    table.ForeignKey(
                        name: "FK_MealPlans_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FoodLogs",
                columns: table => new
                {
                    FoodLogId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    FoodId = table.Column<int>(type: "integer", nullable: false),
                    MealType = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodLogs", x => x.FoodLogId);
                    table.ForeignKey(
                        name: "FK_FoodLogs_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FoodLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Meals",
                columns: table => new
                {
                    MealId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MealPlanId = table.Column<int>(type: "integer", nullable: false),
                    MealType = table.Column<int>(type: "integer", nullable: false),
                    Time = table.Column<TimeOnly>(type: "time without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meals", x => x.MealId);
                    table.ForeignKey(
                        name: "FK_Meals_MealPlans_MealPlanId",
                        column: x => x.MealPlanId,
                        principalTable: "MealPlans",
                        principalColumn: "MealPlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MealItems",
                columns: table => new
                {
                    MealItemId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MealId = table.Column<int>(type: "integer", nullable: false),
                    FoodId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealItems", x => x.MealItemId);
                    table.ForeignKey(
                        name: "FK_MealItems_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MealItems_Meals_MealId",
                        column: x => x.MealId,
                        principalTable: "Meals",
                        principalColumn: "MealId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "FoodId", "Active", "Calories", "Carbohydrates", "CreatedDate", "Fat", "Name", "Protein", "SearchName" },
                values: new object[,]
                {
                    { 1, true, 128m, 28.1m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Arroz branco cozido", 2.5m, "ARROZ BRANCO COZIDO" },
                    { 2, true, 124m, 25.8m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 1.0m, "Arroz integral cozido", 2.6m, "ARROZ INTEGRAL COZIDO" },
                    { 3, true, 158m, 30.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.9m, "Macarrão cozido", 5.8m, "MACARRAO COZIDO" },
                    { 4, true, 52m, 11.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Batata inglesa cozida", 1.2m, "BATATA INGLESA COZIDA" },
                    { 5, true, 77m, 18.4m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Batata-doce cozida", 0.6m, "BATATA-DOCE COZIDA" },
                    { 6, true, 125m, 30.1m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.3m, "Mandioca cozida", 0.6m, "MANDIOCA COZIDA" },
                    { 7, true, 113m, 25.3m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.7m, "Cuscuz de milho cozido", 2.2m, "CUSCUZ DE MILHO COZIDO" },
                    { 8, true, 300m, 58.6m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 3.1m, "Pão francês", 8.0m, "PAO FRANCES" },
                    { 9, true, 253m, 49.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 3.7m, "Pão de forma integral", 9.4m, "PAO DE FORMA INTEGRAL" },
                    { 10, true, 394m, 66.6m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 8.5m, "Aveia em flocos", 13.9m, "AVEIA EM FLOCOS" },
                    { 11, true, 240m, 60.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.0m, "Goma de tapioca", 0.0m, "GOMA DE TAPIOCA" },
                    { 12, true, 420m, 66.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 13.0m, "Granola", 10.0m, "GRANOLA" },
                    { 13, true, 363m, 34.2m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 24.6m, "Pão de queijo", 5.1m, "PAO DE QUEIJO" },
                    { 14, true, 76m, 13.6m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.5m, "Feijão carioca cozido", 4.8m, "FEIJAO CARIOCA COZIDO" },
                    { 15, true, 77m, 14.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.5m, "Feijão preto cozido", 4.5m, "FEIJAO PRETO COZIDO" },
                    { 16, true, 93m, 16.3m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.5m, "Lentilha cozida", 6.3m, "LENTILHA COZIDA" },
                    { 17, true, 164m, 27.4m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 2.6m, "Grão-de-bico cozido", 8.9m, "GRAO-DE-BICO COZIDO" },
                    { 18, true, 159m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 2.5m, "Peito de frango grelhado", 32.0m, "PEITO DE FRANGO GRELHADO" },
                    { 19, true, 215m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 11.2m, "Coxa de frango assada", 28.5m, "COXA DE FRANGO ASSADA" },
                    { 20, true, 219m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 7.3m, "Patinho bovino grelhado", 35.9m, "PATINHO BOVINO GRELHADO" },
                    { 21, true, 212m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10.9m, "Carne moída refogada", 26.7m, "CARNE MOIDA REFOGADA" },
                    { 22, true, 128m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 2.7m, "Filé de tilápia grelhado", 26.2m, "FILE DE TILAPIA GRELHADO" },
                    { 23, true, 229m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 14.0m, "Salmão grelhado", 23.9m, "SALMAO GRELHADO" },
                    { 24, true, 116m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.8m, "Atum em lata (em água)", 25.5m, "ATUM EM LATA (EM AGUA)" },
                    { 25, true, 210m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 6.4m, "Lombo suíno assado", 35.7m, "LOMBO SUINO ASSADO" },
                    { 26, true, 146m, 0.6m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 9.5m, "Ovo de galinha cozido", 13.3m, "OVO DE GALINHA COZIDO" },
                    { 27, true, 52m, 0.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Clara de ovo cozida", 10.9m, "CLARA DE OVO COZIDA" },
                    { 28, true, 61m, 4.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 3.3m, "Leite integral", 3.2m, "LEITE INTEGRAL" },
                    { 29, true, 35m, 4.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Leite desnatado", 3.4m, "LEITE DESNATADO" },
                    { 30, true, 51m, 1.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 3.0m, "Iogurte natural", 4.1m, "IOGURTE NATURAL" },
                    { 31, true, 264m, 3.2m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 20.2m, "Queijo minas frescal", 17.4m, "QUEIJO MINAS FRESCAL" },
                    { 32, true, 330m, 3.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 25.2m, "Queijo muçarela", 22.6m, "QUEIJO MUCARELA" },
                    { 33, true, 257m, 2.4m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 23.4m, "Requeijão cremoso", 9.6m, "REQUEIJAO CREMOSO" },
                    { 34, true, 400m, 8.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 6.0m, "Whey protein (pó)", 80.0m, "WHEY PROTEIN (PO)" },
                    { 35, true, 98m, 26.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Banana prata", 1.3m, "BANANA PRATA" },
                    { 36, true, 56m, 15.2m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Maçã", 0.3m, "MACA" },
                    { 37, true, 40m, 10.4m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Mamão papaia", 0.5m, "MAMAO PAPAIA" },
                    { 38, true, 37m, 8.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Laranja", 1.0m, "LARANJA" },
                    { 39, true, 30m, 6.8m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.3m, "Morango", 0.9m, "MORANGO" },
                    { 40, true, 96m, 6.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 8.4m, "Abacate", 1.2m, "ABACATE" },
                    { 41, true, 64m, 16.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.3m, "Manga", 0.4m, "MANGA" },
                    { 42, true, 53m, 13.6m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Uva", 0.7m, "UVA" },
                    { 43, true, 11m, 1.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Alface", 1.3m, "ALFACE" },
                    { 44, true, 15m, 3.1m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Tomate", 1.1m, "TOMATE" },
                    { 45, true, 25m, 4.4m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.5m, "Brócolis cozido", 2.1m, "BROCOLIS COZIDO" },
                    { 46, true, 34m, 7.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Cenoura crua", 1.3m, "CENOURA CRUA" },
                    { 47, true, 15m, 3.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.2m, "Abobrinha cozida", 1.1m, "ABOBRINHA COZIDA" },
                    { 48, true, 10m, 2.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Pepino", 0.9m, "PEPINO" },
                    { 49, true, 884m, 0.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 100.0m, "Azeite de oliva", 0.0m, "AZEITE DE OLIVA" },
                    { 50, true, 726m, 0.1m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 82.4m, "Manteiga", 0.4m, "MANTEIGA" },
                    { 51, true, 589m, 20.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 50.0m, "Pasta de amendoim", 25.0m, "PASTA DE AMENDOIM" },
                    { 52, true, 606m, 18.7m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 54.0m, "Amendoim torrado", 22.5m, "AMENDOIM TORRADO" },
                    { 53, true, 643m, 15.1m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 63.5m, "Castanha-do-pará", 14.5m, "CASTANHA-DO-PARA" },
                    { 54, true, 309m, 84.0m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.0m, "Mel", 0.0m, "MEL" },
                    { 55, true, 387m, 99.5m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.0m, "Açúcar refinado", 0.3m, "ACUCAR REFINADO" },
                    { 56, true, 598m, 45.9m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 42.6m, "Chocolate amargo 70%", 7.8m, "CHOCOLATE AMARGO 70%" },
                    { 57, true, 9m, 1.5m, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), 0.1m, "Café sem açúcar", 0.7m, "CAFE SEM ACUCAR" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodLogs_FoodId",
                table: "FoodLogs",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodLogs_UserId_Date",
                table: "FoodLogs",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Foods_SearchName",
                table: "Foods",
                column: "SearchName");

            migrationBuilder.CreateIndex(
                name: "IX_MealItems_FoodId",
                table: "MealItems",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_MealItems_MealId",
                table: "MealItems",
                column: "MealId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlans_UserId",
                table: "MealPlans",
                column: "UserId",
                unique: true,
                filter: "\"Active\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Meals_MealPlanId_MealType",
                table: "Meals",
                columns: new[] { "MealPlanId", "MealType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodLogs");

            migrationBuilder.DropTable(
                name: "MealItems");

            migrationBuilder.DropTable(
                name: "Foods");

            migrationBuilder.DropTable(
                name: "Meals");

            migrationBuilder.DropTable(
                name: "MealPlans");
        }
    }
}
