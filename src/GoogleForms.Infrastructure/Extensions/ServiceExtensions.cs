using GoogleForms.Core.Interfaces;
using GoogleForms.Infrastructure.Data;
using GoogleForms.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GoogleForms.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(opts =>
            opts.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly("GoogleForms.Infrastructure")));

        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IFormService,       FormService>();
        services.AddScoped<IResponseService,   ResponseService>();
        services.AddScoped<IUserService,       UserService>();

        return services;
    }
}
