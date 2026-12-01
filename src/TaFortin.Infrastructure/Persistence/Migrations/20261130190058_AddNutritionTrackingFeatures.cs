using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaFortin.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNutritionTrackingFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WaterTarget",
                table: "MealPlans",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Foods",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            // Alimentos que já existem no banco vieram do catálogo inicial (FoodSource.Catalog = 1).
            migrationBuilder.AddColumn<int>(
                name: "Source",
                table: "Foods",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Foods",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FoodServings",
                columns: table => new
                {
                    FoodServingId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FoodId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodServings", x => x.FoodServingId);
                    table.ForeignKey(
                        name: "FK_FoodServings_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WaterLogs",
                columns: table => new
                {
                    WaterLogId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterLogs", x => x.WaterLogId);
                    table.ForeignKey(
                        name: "FK_WaterLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "FoodServings",
                columns: new[] { "FoodServingId", "Description", "FoodId", "Quantity" },
                values: new object[,]
                {
                    { 1, "1 colher de sopa", 1, 25m },
                    { 2, "1 escumadeira", 1, 90m },
                    { 3, "1 colher de sopa", 2, 25m },
                    { 4, "1 escumadeira", 2, 90m },
                    { 5, "1 pegador", 3, 110m },
                    { 6, "1 unidade média", 4, 140m },
                    { 7, "1 unidade média", 5, 130m },
                    { 8, "1 pedaço médio", 6, 100m },
                    { 9, "1 fatia", 7, 100m },
                    { 10, "1 unidade", 8, 50m },
                    { 11, "1 fatia", 9, 25m },
                    { 12, "1 colher de sopa", 10, 15m },
                    { 13, "1 colher de sopa", 11, 15m },
                    { 14, "1 tapioca média", 11, 60m },
                    { 15, "1 colher de sopa", 12, 12m },
                    { 16, "1 unidade média", 13, 40m },
                    { 17, "1 concha", 14, 86m },
                    { 18, "1 concha", 15, 86m },
                    { 19, "1 concha", 16, 90m },
                    { 20, "1 colher de sopa", 17, 22m },
                    { 21, "1 filé médio", 18, 120m },
                    { 22, "1 unidade", 19, 90m },
                    { 23, "1 bife médio", 20, 100m },
                    { 24, "1 colher de sopa", 21, 25m },
                    { 25, "1 filé", 22, 120m },
                    { 26, "1 posta", 23, 150m },
                    { 27, "1 lata drenada", 24, 120m },
                    { 28, "1 fatia", 25, 100m },
                    { 29, "1 unidade", 26, 50m },
                    { 30, "1 clara", 27, 33m },
                    { 31, "1 copo (200 ml)", 28, 206m },
                    { 32, "1 copo (200 ml)", 29, 206m },
                    { 33, "1 pote", 30, 170m },
                    { 34, "1 fatia", 31, 30m },
                    { 35, "1 fatia", 32, 15m },
                    { 36, "1 colher de sopa", 33, 30m },
                    { 37, "1 scoop", 34, 30m },
                    { 38, "1 unidade", 35, 65m },
                    { 39, "1 unidade média", 36, 130m },
                    { 40, "1/2 unidade", 37, 155m },
                    { 41, "1 unidade", 38, 180m },
                    { 42, "1 unidade", 39, 12m },
                    { 43, "1 colher de sopa", 40, 30m },
                    { 44, "1 fatia", 41, 80m },
                    { 45, "10 bagos", 42, 50m },
                    { 46, "1 folha", 43, 10m },
                    { 47, "1 fatia", 44, 15m },
                    { 48, "1 unidade média", 44, 100m },
                    { 49, "1 ramo", 45, 30m },
                    { 50, "1 colher de sopa ralada", 46, 12m },
                    { 51, "1 colher de sopa", 47, 25m },
                    { 52, "1 fatia", 48, 10m },
                    { 53, "1 colher de sopa", 49, 13m },
                    { 54, "1 colher de chá", 50, 5m },
                    { 55, "1 colher de sopa", 51, 15m },
                    { 56, "1 punhado", 52, 30m },
                    { 57, "1 unidade", 53, 4m },
                    { 58, "1 colher de sopa", 54, 21m },
                    { 59, "1 colher de chá", 55, 5m },
                    { 60, "1 quadrado", 56, 10m },
                    { 61, "1 xícara (50 ml)", 57, 50m }
                });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 1,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 2,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 3,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 4,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 5,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 6,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 7,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 8,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 9,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 10,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 11,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 12,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 13,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 14,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 15,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 16,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 17,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 18,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 19,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 20,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 21,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 22,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 23,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 24,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 25,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 26,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 27,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 28,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 29,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 30,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 31,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 32,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 33,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 34,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 35,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 36,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 37,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 38,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 39,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 40,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 41,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 42,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 43,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 44,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 45,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 46,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 47,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 48,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 49,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 50,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 51,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 52,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 53,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 54,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 55,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 56,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.UpdateData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 57,
                columns: new[] { "ExternalId", "Source", "UserId" },
                values: new object[] { null, 1, null });

            migrationBuilder.CreateIndex(
                name: "IX_Foods_Source_ExternalId",
                table: "Foods",
                columns: new[] { "Source", "ExternalId" },
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Foods_UserId",
                table: "Foods",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodServings_FoodId",
                table: "FoodServings",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_WaterLogs_UserId_Date",
                table: "WaterLogs",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.AddForeignKey(
                name: "FK_Foods_Users_UserId",
                table: "Foods",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Foods_Users_UserId",
                table: "Foods");

            migrationBuilder.DropTable(
                name: "FoodServings");

            migrationBuilder.DropTable(
                name: "WaterLogs");

            migrationBuilder.DropIndex(
                name: "IX_Foods_Source_ExternalId",
                table: "Foods");

            migrationBuilder.DropIndex(
                name: "IX_Foods_UserId",
                table: "Foods");

            migrationBuilder.DropColumn(
                name: "WaterTarget",
                table: "MealPlans");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Foods");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "Foods");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Foods");
        }
    }
}
