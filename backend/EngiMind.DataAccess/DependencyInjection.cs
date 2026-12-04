using EngiMind.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EngiMind.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddEngiMindDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The 'DefaultConnection' connection string is not configured.");
        }

        services.AddDbContext<EngiMindDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
