using DnsClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Infrastructure.ExternalServices.Email;
using TaFortin.Infrastructure.Persistence;
using TaFortin.Infrastructure.Persistence.Repositories;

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

            services.AddSingleton<ILookupClient>(_ => new LookupClient(new LookupClientOptions
            {
                UseCache = true,
                Timeout = TimeSpan.FromSeconds(5)
            }));

            services.AddScoped<IEmailVerificationService, EmailVerificationService>();

            return services;
        }
    }
}
