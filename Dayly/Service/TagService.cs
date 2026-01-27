using Dayly.Common;
using Dayly.Data;
using Dayly.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dayly.Service;

public class TagService : ITagService
{
    private readonly AppDbContext _dbContext;

    public TagService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ServiceResult<List<PreTag>>> GetAllTags()
    {
        try
        {
            var tags = await _dbContext.Tags
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();

            return ServiceResult<List<PreTag>>.SuccessResult(tags);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<PreTag>>.FailureResult(
                $"Failed to load tags: {ex.Message}"
            );
        }
    }
}
