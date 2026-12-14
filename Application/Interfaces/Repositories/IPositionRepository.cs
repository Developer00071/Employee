using Application.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IPositionRepository
{
    Task<(List<Position> Items, int TotalRecords)> GetPositionsAsync(PositionFilter filter, CancellationToken cancellationToken);
    Task<Position?> GetPositionAsync(int id, CancellationToken cancellationToken);
    Task<bool> AddPositionAsync(Position entity, CancellationToken cancellationToken);
    Task<bool> UpdatePositionAsync(Position entity, CancellationToken cancellationToken);
    Task<bool> DeletePositionAsync(int id, CancellationToken cancellationToken);
}
