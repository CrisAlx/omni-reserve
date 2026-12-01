using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Infrastructure.Persistence;
using OmniReserve.Infrastructure.Security;

namespace OmniReserve.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            var jwtSection = configuration.GetSection(JwtSettings.SectionName);
            services.Configure<JwtSettings>(options =>
            {
                options.Secret = jwtSection["Secret"] ?? string.Empty;
                options.Issuer = jwtSection["Issuer"] ?? string.Empty;
                options.Audience = jwtSection["Audience"] ?? string.Empty;
                options.ExpiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var minutes) ? minutes : 60;
            });

            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
            services.AddScoped<IJwtProvider, JwtProvider>();

            return services;
        }
    }
}