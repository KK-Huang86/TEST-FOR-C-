using DiPractice.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Step 1: register services (the "order list") ----
// When someone asks for IReadingStore, give them ReadingStore. One copy for the whole app.
builder.Services.AddSingleton<IReadingStore, ReadingStore>();

// New copy per HTTP request.
builder.Services.AddScoped<RequestContext>();
builder.Services.AddScoped<ReportService>();

// Background service, started automatically on app.Run().
builder.Services.AddHostedService<FakeDeviceService>();

// ---- Step 2: build ----
var app = builder.Build();

// ---- Step 3: use ----
// Parameters are filled in by DI. Open http://localhost:5000/ and refresh a few times.
app.MapGet("/", (IReadingStore store, RequestContext context, ReportService report) => new
{
    storeId = store.InstanceId,              // same on every refresh  -> Singleton
    contextIdSeenByEndpoint = context.InstanceId, // changes on every refresh -> Scoped
    report = report.Build(),                 // contextIdSeenByReportService equals the one above
});

app.Run();
