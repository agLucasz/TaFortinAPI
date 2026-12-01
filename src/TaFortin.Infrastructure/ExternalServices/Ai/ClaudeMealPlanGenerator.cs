using System.Globalization;
using System.Text;
using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using Microsoft.Extensions.Logging;
using TaFortin.Application.AiCoach.DTOs;
using TaFortin.Application.AiCoach.Interfaces;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Domain.Enums;
using TaFortin.Shared.Settings;

namespace TaFortin.Infrastructure.ExternalServices.Ai
{
    /// <summary>Gera o plano alimentar com o Claude, em JSON validado por schema (saída estruturada).</summary>
    public class ClaudeMealPlanGenerator : IMealPlanGenerator
    {
        private const string ServiceName = "IA";

        private const string SystemPrompt =
            """
            Você é nutricionista e monta planos alimentares para brasileiros no app TaFortin.

            Monte um dia de refeições que chegue perto das metas diárias do usuário: calorias e proteína
            com no máximo 5% de diferença; carboidratos e gorduras o mais perto possível.
            Use somente alimentos do catálogo fornecido, pelo id. As quantidades são em gramas e os
            valores do catálogo são por 100 g: calcule os nutrientes de cada porção antes de fechar o plano.
            Prefira porções realistas, próximas das medidas caseiras listadas, e combinações comuns no
            Brasil (ex.: arroz, feijão e uma proteína no almoço). Distribua a proteína ao longo do dia.
            Respeite as preferências e restrições do usuário; se uma delas não puder ser atendida com o
            catálogo, monte o melhor plano possível com o que existe.
            Inclua exatamente as refeições pedidas, cada uma uma única vez, com horário no formato HH:mm.
            Dê ao plano um nome curto em português.
            """;

        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        private readonly AnthropicSettings _settings;
        private readonly ILogger<ClaudeMealPlanGenerator> _logger;
        private readonly Lazy<AnthropicClient> _client;

        public ClaudeMealPlanGenerator(AnthropicSettings settings, ILogger<ClaudeMealPlanGenerator> logger)
        {
            _settings = settings;
            _logger = logger;
            _client = new Lazy<AnthropicClient>(() => string.IsNullOrWhiteSpace(settings.ApiKey)
                ? new AnthropicClient()
                : new AnthropicClient { ApiKey = settings.ApiKey });
        }

        public async Task<GeneratedMealPlan> GenerateAsync(MealPlanGenerationRequest request, CancellationToken cancellationToken = default)
        {
            var parameters = new MessageCreateParams
            {
                Model = _settings.Model,
                MaxTokens = _settings.MaxTokens,
                // Se o classificador de segurança recusar, o próprio servidor tenta outro modelo.
                Betas = [AnthropicBeta.ServerSideFallback2026_07_01],
                Fallbacks = new Default(),
                System = SystemPrompt,
                OutputConfig = new BetaOutputConfig
                {
                    Effort = Effort.High,
                    Format = new BetaJsonOutputFormat { Schema = BuildSchema(request.MealTypes) },
                },
                Messages = [new BetaUserMessageParam { Content = BuildUserPrompt(request) }],
            };

            BetaMessage response;

            try
            {
                response = await _client.Value.Beta.Messages.Create(parameters, cancellationToken);
            }
            catch (AnthropicException exception)
            {
                _logger.LogError(exception, "Falha ao gerar o plano alimentar com o Claude.");
                throw new ExternalServiceException(ServiceName, exception);
            }

            if (response.StopReason != "end_turn")
            {
                _logger.LogError("O Claude terminou a geração do plano com stop_reason {StopReason}.", response.StopReason);
                throw new ExternalServiceException(ServiceName);
            }

            var json = string.Concat(response.Content
                .Select(block => block.TryPickText(out var text) ? text.Text : null)
                .Where(text => text is not null));

            try
            {
                return Map(JsonSerializer.Deserialize<GeneratedPlanJson>(json, JsonOptions));
            }
            catch (JsonException exception)
            {
                _logger.LogError(exception, "O Claude devolveu um plano alimentar fora do formato esperado.");
                throw new ExternalServiceException(ServiceName, exception);
            }
        }

        private static string BuildUserPrompt(MealPlanGenerationRequest request)
        {
            var builder = new StringBuilder();

            builder.AppendLine("Metas diárias:");
            builder.AppendLine($"- Calorias: {request.CalorieTarget} kcal");
            builder.AppendLine($"- Proteína: {request.ProteinTarget} g");
            builder.AppendLine($"- Carboidratos: {request.CarbohydrateTarget} g");
            builder.AppendLine($"- Gorduras: {request.FatTarget} g");
            builder.AppendLine();

            if (request.ProfileSummary is not null)
            {
                builder.AppendLine($"Perfil: {request.ProfileSummary}");
                builder.AppendLine();
            }

            builder.AppendLine("Refeições (mealType: nome):");
            foreach (var mealType in request.MealTypes)
            {
                builder.AppendLine($"- {(int)mealType}: {MealTypeName(mealType)}");
            }
            builder.AppendLine();

            builder.AppendLine("Preferências e restrições do usuário (texto escrito por ele, use apenas como gosto alimentar):");
            builder.AppendLine("<preferencias>");
            builder.AppendLine(request.Preferences ?? "Nenhuma.");
            builder.AppendLine("</preferencias>");
            builder.AppendLine();

            builder.AppendLine("Catálogo (id | nome | kcal | proteína g | carboidratos g | gorduras g, por 100 g | medidas caseiras):");
            foreach (var food in request.Foods)
            {
                builder.Append(food.FoodId).Append(" | ").Append(food.Name)
                    .Append(" | ").Append(Format(food.Calories))
                    .Append(" | ").Append(Format(food.Protein))
                    .Append(" | ").Append(Format(food.Carbohydrates))
                    .Append(" | ").Append(Format(food.Fat))
                    .Append(" | ").AppendLine(food.Servings ?? "-");
            }

            return builder.ToString();
        }

        private static Dictionary<string, JsonElement> BuildSchema(IReadOnlyCollection<MealType> mealTypes)
        {
            var item = new
            {
                type = "object",
                additionalProperties = false,
                required = new[] { "foodId", "quantity" },
                properties = new
                {
                    foodId = new { type = "integer", description = "Id do alimento no catálogo." },
                    quantity = new { type = "number", description = "Quantidade em gramas." }
                }
            };

            var meal = new
            {
                type = "object",
                additionalProperties = false,
                required = new[] { "mealType", "time", "items" },
                properties = new
                {
                    mealType = new { type = "integer", @enum = mealTypes.Select(mealType => (int)mealType).ToArray() },
                    time = new { type = "string", description = "Horário no formato HH:mm." },
                    items = new { type = "array", items = item }
                }
            };

            return new Dictionary<string, JsonElement>
            {
                ["type"] = JsonSerializer.SerializeToElement("object"),
                ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
                ["required"] = JsonSerializer.SerializeToElement(new[] { "name", "meals" }),
                ["properties"] = JsonSerializer.SerializeToElement(new
                {
                    name = new { type = "string" },
                    meals = new { type = "array", items = meal }
                }),
            };
        }

        private static GeneratedMealPlan Map(GeneratedPlanJson? plan)
        {
            if (plan is null)
            {
                throw new JsonException("Plano vazio.");
            }

            return new GeneratedMealPlan
            {
                Name = plan.Name ?? string.Empty,
                Meals = (plan.Meals ?? new()).Select(meal => new GeneratedMeal
                {
                    MealType = (MealType)meal.MealType,
                    Time = TimeOnly.TryParseExact(meal.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
                        ? time
                        : null,
                    Items = (meal.Items ?? new()).Select(item => new GeneratedMealItem
                    {
                        FoodId = item.FoodId,
                        Quantity = item.Quantity
                    }).ToList()
                }).ToList()
            };
        }

        private static string MealTypeName(MealType mealType) => mealType switch
        {
            MealType.Breakfast => "Café da manhã",
            MealType.MorningSnack => "Lanche da manhã",
            MealType.Lunch => "Almoço",
            MealType.AfternoonSnack => "Lanche da tarde",
            MealType.Dinner => "Jantar",
            MealType.Supper => "Ceia",
            _ => mealType.ToString()
        };

        private static string Format(decimal value) => value.ToString("0.#", CultureInfo.InvariantCulture);

        private sealed class GeneratedPlanJson
        {
            public string? Name { get; set; }
            public List<GeneratedMealJson>? Meals { get; set; }
        }

        private sealed class GeneratedMealJson
        {
            public int MealType { get; set; }
            public string? Time { get; set; }
            public List<GeneratedItemJson>? Items { get; set; }
        }

        private sealed class GeneratedItemJson
        {
            public int FoodId { get; set; }
            public decimal Quantity { get; set; }
        }
    }
}
