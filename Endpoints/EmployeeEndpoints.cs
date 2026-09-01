using backendDemo.Services;

namespace backendDemo.Endpoints;

public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/employees", (IEmployeeService employeeService) => employeeService.GetEmployees())
            .WithName("GetEmployees")
            .WithOpenApi();

        return app;
    }
}
