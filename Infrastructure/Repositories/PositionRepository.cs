using Application.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PositionRepository(AppDbContext appDbContext) : IPositionRepository
{
    public async Task<(List<Position> Items, int TotalRecords)> GetPositionsAsync(
        PositionFilter filter,
        CancellationToken cancellationToken)
    {
        var query = appDbContext.Positions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            query = query.Where(p => EF.Functions.ILike(p.Title, $"%{filter.Title.Trim()}%"));
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Title)
            .ThenBy(p => p.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalRecords);
    }

    public Task<Position?> GetPositionAsync(int id, CancellationToken cancellationToken)
    {
        return appDbContext.Positions
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<bool> AddPositionAsync(Position entity, CancellationToken cancellationToken)
    {
        await appDbContext.Positions.AddAsync(entity, cancellationToken);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdatePositionAsync(Position entity, CancellationToken cancellationToken)
    {
        appDbContext.Positions.Update(entity);
        return await appDbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeletePositionAsync(int id, CancellationToken cancellationToken)
    {
        var deletedRows = await appDbContext.Positions
            .Where(entity => entity.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deletedRows > 0;
    }
}
