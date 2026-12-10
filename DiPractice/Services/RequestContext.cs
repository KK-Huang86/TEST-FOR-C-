namespace DiPractice.Services;

// Registered as Scoped: a new copy per HTTP request, shared inside that request.
public class RequestContext
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
