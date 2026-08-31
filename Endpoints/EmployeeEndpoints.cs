using backendDemo.Services;

namespace backendDemo.Endpoints;

public static class EmployeeEndpoints
{
    public static WebApplication MapEmployeeEndpoints(this WebApplication app)
    {
        app.MapGet("/employees", (IEmployeeService employeeService) => employeeService.GetAll())
            .WithName("GetEmployees")
            .WithOpenApi();

        return app;
    }
}
