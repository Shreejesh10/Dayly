using Dayly.Common;
using Dayly.Entities;


namespace Dayly.Service;

public interface ITagService
{
    Task<ServiceResult<List<PreTag>>> GetAllTags();

}
