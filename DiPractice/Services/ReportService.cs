namespace DiPractice.Services;

// Scoped. Asks for two dependencies in its constructor; the DI container supplies them.
public class ReportService
{
    private readonly IReadingStore _store;
    private readonly RequestContext _context;

    public ReportService(IReadingStore store, RequestContext context)
    {
        _store = store;
        _context = context;
    }

    public object Build()
    {
        var all = _store.GetAll();
        return new
        {
            count = all.Count,
            latest = all.LastOrDefault(),
            contextIdSeenByReportService = _context.InstanceId,
        };
    }
}
