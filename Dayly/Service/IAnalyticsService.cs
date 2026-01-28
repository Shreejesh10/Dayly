using Dayly.Common;
using Dayly.Models;

namespace Dayly.Service;

public interface IAnalyticsService
{
    Task<ServiceResult<AnalyticsDataModel>> GetAnalytics(DateTime? startDate = null, DateTime? endDate = null);
    Task<ServiceResult<byte[]>> ExportJournalsToPdf(DateTime startDate, DateTime endDate);
}