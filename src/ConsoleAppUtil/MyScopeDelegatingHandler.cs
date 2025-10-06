namespace ConsoleAppUtil;

public class MyScopeDelegatingHandler(MyScopedService service) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.TryAddWithoutValidation("Custom-Header", "CustomHeaderValue");
        request.Headers.TryAddWithoutValidation("Scope-Key", $"{service.Key}");

        return base.SendAsync(request, cancellationToken);
    }
}
