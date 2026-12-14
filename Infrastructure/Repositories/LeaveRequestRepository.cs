using Application.Extensions;
using Application.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LeaveRequestRepository(AppDbContext appDbContext) : ILeaveRequestRepository
{
    public async Task<(List<LeaveRequest> Items, int TotalRecords)> GetLeaveRequestsAsync(
        LeaveRequestFilter filter,
        CancellationToken cancellationToken)
    {
        var query = appDbContext.LeaveRequests.AsNoTracking();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(l => l.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(l => l.Status == filter.Status.Value);
        }

        if (filter.LeaveType.HasValue)
        {
            query = query.Where(l => l.LeaveType == filter.LeaveType.Value);
        }

        if (filter.From.HasValue)
        {
            var from = filter.From.Value.ToUtc();
            query = query.Where(l => l.EndDate >= from);
        }

        if (filter.To.HasValue)
        {
            var to = filter.To.Value.ToUtc();
            query = query.Where(l => l.StartDate <= to);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(l => l.StartDate)
            .ThenBy(l => l.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalRecords);
    }

    public Task<LeaveRequest?> GetLeaveRequestAsync(int id, CancellationToken cancellationToken)
    {
        return appDbContext.LeaveRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<bool> AddLeaveRequestAsync(LeaveRequest entity, CancellationToken cancellationToken)
    {
        await appDbContext.LeaveRequests.AddAsync(entity, cancellationToken);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateLeaveRequestAsync(LeaveRequest entity, CancellationToken cancellationToken)
    {
        appDbContext.LeaveRequests.Update(entity);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteLeaveRequestAsync(int id, CancellationToken cancellationToken)
    {
        var deletedRows = await appDbContext.LeaveRequests
            .Where(entity => entity.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deletedRows > 0;
    }
}
