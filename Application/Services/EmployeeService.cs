using System.Net;
using Application.DTOs;
using Application.Extensions;
using Application.Filters;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Models;

namespace Application.Servers;

public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeServer
{
    private const string NotFoundMessage = "Employee not found.";

    public async Task<PagedResponse<GetEmployeeDto>> GetEmployeesAsync(
        EmployeeFilter filter,
        CancellationToken cancellationToken)
    {
        var (employees, totalRecords) = await employeeRepository.GetEmployeesAsync(filter, cancellationToken);
        var data = employees.Select(ToDto).ToList();
        return new PagedResponse<GetEmployeeDto>(
            data, filter.PageNumber, filter.PageSize, totalRecords, "Employees retrieved.");
    }

    public async Task<ApiResponse<GetEmployeeDto>> GetEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        var employee = await employeeRepository.GetEmployeeAsync(id, cancellationToken);
        return employee is null
            ? ApiResponse<GetEmployeeDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage)
            : ApiResponse<GetEmployeeDto>.Ok(ToDto(employee), "Employee retrieved.");
    }

    public async Task<ApiResponse<GetEmployeeDto>> AddEmployeeAsync(
        CreateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Hiredate = dto.Hiredate.ToUtc(),
            Salary = dto.Salary,
            IsActive = dto.IsActive,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId
        };

        var isAdded = await employeeRepository.AddEmployeeAsync(employee, cancellationToken);
        return isAdded
            ? ApiResponse<GetEmployeeDto>.Created(ToDto(employee), "Employee created.")
            : ApiResponse<GetEmployeeDto>.Fail(HttpStatusCode.BadRequest, "Employee was not created.");
    }

    public async Task<ApiResponse<GetEmployeeDto>> UpdateEmployeeAsync(
        int id,
        UpdateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var employee = await employeeRepository.GetEmployeeAsync(id, cancellationToken);
        if (employee is null)
        {
            return ApiResponse<GetEmployeeDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
        }

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.Hiredate = dto.Hiredate.ToUtc();
        employee.Salary = dto.Salary;
        employee.IsActive = dto.IsActive;
        employee.DepartmentId = dto.DepartmentId;
        employee.PositionId = dto.PositionId;

        var isUpdated = await employeeRepository.UpdateEmployeeAsync(employee, cancellationToken);
        return isUpdated
            ? ApiResponse<GetEmployeeDto>.Ok(ToDto(employee), "Employee updated.")
            : ApiResponse<GetEmployeeDto>.Fail(HttpStatusCode.BadRequest, "Employee was not updated.");
    }

    public async Task<ApiResponse<bool>> DeleteEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        var isDeleted = await employeeRepository.DeleteEmployeeAsync(id, cancellationToken);
        return isDeleted
            ? ApiResponse<bool>.Ok(true, "Employee deleted.")
            : ApiResponse<bool>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
    }

    private static GetEmployeeDto ToDto(Employee employee)
    {
        return new GetEmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Hiredate = employee.Hiredate,
            Salary = employee.Salary,
            IsActive = employee.IsActive,
            DepartmentId = employee.DepartmentId,
            PositionId = employee.PositionId
        };
    }
}
