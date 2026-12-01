using DnsClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaFortin.Application.AiCoach.Interfaces;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Infrastructure.BackgroundServices;
using TaFortin.Infrastructure.ExternalServices.Ai;
using TaFortin.Infrastructure.ExternalServices.Email;
using TaFortin.Infrastructure.ExternalServices.Nutrition;
using TaFortin.Infrastructure.ExternalServices.ViaCep;
using TaFortin.Infrastructure.ExternalServices.Wger;
using TaFortin.Infrastructure.Persistence;
using TaFortin.Infrastructure.Persistence.Repositories;
using TaFortin.Infrastructure.Security;
using TaFortin.Shared.Settings;

namespace TaFortin.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<IExerciseRepository, ExerciseRepository>();
            services.AddScoped<IWorkoutRepository, WorkoutRepository>();
            services.AddScoped<IWorkoutSessionRepository, WorkoutSessionRepository>();
            services.AddScoped<IFoodRepository, FoodRepository>();
            services.AddScoped<IMealPlanRepository, MealPlanRepository>();
            services.AddScoped<IFoodLogRepository, FoodLogRepository>();
            services.AddScoped<IWaterLogRepository, WaterLogRepository>();

            var viaCepSettings = configuration.GetSection(ViaCepSettings.SectionName).Get<ViaCepSettings>()
                ?? new ViaCepSettings();

            services.AddHttpClient<IViaCepService, ViaCepService>(client =>
            {
                client.BaseAddress = new Uri(viaCepSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(viaCepSettings.TimeoutInSeconds);
            });

            var wgerSettings = configuration.GetSection(WgerSettings.SectionName).Get<WgerSettings>() ?? new WgerSettings();
            services.AddHttpClient<IWgerService, WgerService>(client =>
            {
                client.BaseAddress = new Uri(wgerSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(wgerSettings.TimeoutInSeconds);
            });

            var openFoodFactsSettings = configuration.GetSection(OpenFoodFactsSettings.SectionName).Get<OpenFoodFactsSettings>()
                ?? new OpenFoodFactsSettings();

            services.AddSingleton(openFoodFactsSettings);
            services.AddHttpClient<IOpenFoodFactsService, OpenFoodFactsService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(openFoodFactsSettings.TimeoutInSeconds);
                client.DefaultRequestHeaders.UserAgent.ParseAdd(openFoodFactsSettings.UserAgent);
            });

            var anthropicSettings = configuration.GetSection(AnthropicSettings.SectionName).Get<AnthropicSettings>()
                ?? new AnthropicSettings();

            services.AddSingleton(anthropicSettings);
            services.AddSingleton<IMealPlanGenerator, ClaudeMealPlanGenerator>();

            services.AddSingleton<ILookupClient>(_ => new LookupClient(new LookupClientOptions
            {
                UseCache = true,
                Timeout = TimeSpan.FromSeconds(5)
            }));

            services.AddScoped<IEmailVerificationService, EmailVerificationService>();
            services.AddHostedService<ExerciseSyncBackgroundService>();

            var passwordSettings = configuration.GetSection(PasswordSettings.SectionName).Get<PasswordSettings>()
                ?? new PasswordSettings();

            services.AddSingleton(passwordSettings);
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

            var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                ?? new JwtSettings();

            services.AddSingleton(jwtSettings);
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            return services;
        }
    }
}
