using FluentValidation;
using LibraryManagement.Application.Books;
using LibraryManagement.Application.BorrowRecords;
using LibraryManagement.Application.Branches;
using LibraryManagement.Application.Members;
using LibraryManagement.Application.Reservations;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagement.Application.Authentication;

namespace LibraryManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(
            typeof(DependencyInjection).Assembly);
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<
    IAuthenticationService,
    AuthenticationService>();
        services.AddScoped<
            IBorrowRecordService,
            BorrowRecordService>();

        services.AddScoped<
            IReservationService,
            ReservationService>();

        return services;
    }
}