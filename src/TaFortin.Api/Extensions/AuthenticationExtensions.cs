using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TaFortin.Domain.Enums;
using TaFortin.Shared.Auth;
using TaFortin.Shared.Settings;

namespace TaFortin.Api.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                ?? new JwtSettings();

            if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
            {
                throw new InvalidOperationException(
                    $"A chave '{JwtSettings.SectionName}:{nameof(JwtSettings.SecretKey)}' não foi configurada. " +
                    "Defina-a via user-secrets em desenvolvimento ou variável de ambiente em produção.");
            }

            if (Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < JwtSettings.MinimumSecretKeyLength)
            {
                throw new InvalidOperationException(
                    $"A chave '{JwtSettings.SectionName}:{nameof(JwtSettings.SecretKey)}' deve ter no mínimo " +
                    $"{JwtSettings.MinimumSecretKeyLength} bytes.");
            }

            if (jwtSettings.AccessTokenExpirationInMinutes <= 0)
            {
                throw new InvalidOperationException(
                    $"A chave '{JwtSettings.SectionName}:{nameof(JwtSettings.AccessTokenExpirationInMinutes)}' " +
                    "deve ser maior que zero.");
            }

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthConstants.PremiumPolicy, policy =>
                    policy.RequireClaim(
                        AuthConstants.PlanClaim,
                        nameof(SubscriptionPlan.Premium),
                        nameof(SubscriptionPlan.PremiumPlus)));

                options.AddPolicy(AuthConstants.PremiumPlusPolicy, policy =>
                    policy.RequireClaim(
                        AuthConstants.PlanClaim,
                        nameof(SubscriptionPlan.PremiumPlus)));
            });

            return services;
        }
    } 
}
