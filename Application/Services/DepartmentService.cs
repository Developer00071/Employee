using System.Net;
using Application.DTOs;
using Application.Filters;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Models;

namespace Application.Servers;

public class DepartmentService(IDepartmentRepository departmentRepository) : IDepartmentServer
{
    private const string NotFoundMessage = "Department not found.";

    public async Task<PagedResponse<GetDepartmentDto>> GetDepartmentsAsync(
        DepartmentFilter filter,
        CancellationToken cancellationToken)
    {
        var (departments, totalRecords) = await departmentRepository.GetDepartmentsAsync(filter, cancellationToken);
        var data = departments.Select(ToDto).ToList();
        return new PagedResponse<GetDepartmentDto>(
            data, filter.PageNumber, filter.PageSize, totalRecords, "Departments retrieved.");
    }

    public async Task<ApiResponse<GetDepartmentDto>> GetDepartmentAsync(int id, CancellationToken cancellationToken)
    {
        var department = await departmentRepository.GetDepartmentAsync(id, cancellationToken);
        return department is null
            ? ApiResponse<GetDepartmentDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage)
            : ApiResponse<GetDepartmentDto>.Ok(ToDto(department), "Department retrieved.");
    }

    public async Task<ApiResponse<GetDepartmentDto>> AddDepartmentAsync(
        CreateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        var isAdded = await departmentRepository.AddDepartmentAsync(department, cancellationToken);
        return isAdded
            ? ApiResponse<GetDepartmentDto>.Created(ToDto(department), "Department created.")
            : ApiResponse<GetDepartmentDto>.Fail(HttpStatusCode.BadRequest, "Department was not created.");
    }

    public async Task<ApiResponse<GetDepartmentDto>> UpdateDepartmentAsync(
        int id,
        UpdateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var department = await departmentRepository.GetDepartmentAsync(id, cancellationToken);
        if (department is null)
        {
            return ApiResponse<GetDepartmentDto>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
        }

        department.Name = dto.Name;
        department.Description = dto.Description;

        var isUpdated = await departmentRepository.UpdateDepartmentAsync(department, cancellationToken);
        return isUpdated
            ? ApiResponse<GetDepartmentDto>.Ok(ToDto(department), "Department updated.")
            : ApiResponse<GetDepartmentDto>.Fail(HttpStatusCode.BadRequest, "Department was not updated.");
    }

    public async Task<ApiResponse<bool>> DeleteDepartmentAsync(int id, CancellationToken cancellationToken)
    {
        var isDeleted = await departmentRepository.DeleteDepartmentAsync(id, cancellationToken);
        return isDeleted
            ? ApiResponse<bool>.Ok(true, "Department deleted.")
            : ApiResponse<bool>.Fail(HttpStatusCode.NotFound, NotFoundMessage);
    }

    private static GetDepartmentDto ToDto(Department department)
    {
        return new GetDepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            CreatedAt = department.CreatedAt
        };
    }
}
