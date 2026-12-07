using Application.Interfaces.EmployeeInterface;
using Application.Interfaces.UserInterface;
using Application.Services.EmployeeService;
using Application.Services.UserService;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
