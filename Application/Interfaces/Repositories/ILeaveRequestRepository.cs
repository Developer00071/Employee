using Application.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface ILeaveRequestRepository
{
    Task<(List<LeaveRequest> Items, int TotalRecords)> GetLeaveRequestsAsync(LeaveRequestFilter filter, CancellationToken cancellationToken);
    Task<LeaveRequest?> GetLeaveRequestAsync(int id, CancellationToken cancellationToken);
    Task<bool> AddLeaveRequestAsync(LeaveRequest entity, CancellationToken cancellationToken);
    Task<bool> UpdateLeaveRequestAsync(LeaveRequest entity, CancellationToken cancellationToken);
    Task<bool> DeleteLeaveRequestAsync(int id, CancellationToken cancellationToken);
}
