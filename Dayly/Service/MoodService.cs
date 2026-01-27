using Dayly.Common;
using Dayly.Models;
using Dayly.Data;
using Microsoft.EntityFrameworkCore;

namespace Dayly.Service;

public class MoodService : IMoodService
{
    private readonly AppDbContext _dbContext;

    public MoodService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ServiceResult<List<MoodViewModel>>> GetAllMoods()
    {
        try
        {
            var moods = await _dbContext.Moods
                .Select(m => new MoodViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Emoji = m.Emoji
                })
                .ToListAsync();

            return ServiceResult<List<MoodViewModel>>.SuccessResult(moods);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<MoodViewModel>>.FailureResult($"Error fetching moods: {ex.Message}");
        }
    }
}