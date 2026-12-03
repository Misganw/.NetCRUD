using Application.DTOs.Employee;
using Application.Interfaces.EmployeeInterface;
using Domain.Entities;

namespace Application.Services.EmployeeService;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            Email = request.Email,
            Department = request.Department,
            Salary = request.Salary,
            CreatedAtUtc = DateTime.UtcNow,
        };

        var createdEmployee = await _employeeRepository.CreateAsync(employee, cancellationToken);

        return MapToResponse(createdEmployee);
    }

    public async Task<List<EmployeeResponse>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        return employees.Select(MapToResponse).ToList();
    }

    public async Task<EmployeeResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

        return employee is null ? null : MapToResponse(employee);
    }

    public async Task<EmployeeResponse?> UpdateAsync(
        Guid id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

        if (employee is null)
            return null;

        employee.FirstName = request.FirstName;
        employee.MiddleName = request.MiddleName;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.Department = request.Department;
        employee.Salary = request.Salary;

        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        return MapToResponse(employee);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

        if (employee is null)
            return false;

        await _employeeRepository.DeleteAsync(employee, cancellationToken);

        return true;
    }

    private static EmployeeResponse MapToResponse(Employee employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            MiddleName = employee.MiddleName,
            Email = employee.Email,
            Department = employee.Department,
            Salary = employee.Salary,
            CreatedAtUtc = employee.CreatedAtUtc,
        };
    }
}
