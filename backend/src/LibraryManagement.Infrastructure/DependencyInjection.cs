using LibraryManagement.Application.Analytics;
using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Infrastructure.Analytics;
using LibraryManagement.Infrastructure.Persistence;
using LibraryManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagement.Infrastructure.Security;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    string connectionString,
    IConfiguration configuration)
    {
        services.AddDbContext<LibraryDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();

        services.AddScoped<
            IBorrowRecordRepository,
            BorrowRecordRepository>();

        services.AddScoped<
            IReservationRepository,
            ReservationRepository>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        services.Configure<JwtSettings>(
    configuration.GetSection(JwtSettings.SectionName));

        services.AddSingleton<
            IJwtTokenGenerator,
            JwtTokenGenerator>();

        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
