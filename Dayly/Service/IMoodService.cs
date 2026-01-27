using Dayly.Models;
using Dayly.Common;

namespace Dayly.Service;

public interface IMoodService
{
    Task<ServiceResult<List<MoodViewModel>>> GetAllMoods();
}