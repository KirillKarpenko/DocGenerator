using System.Diagnostics;
using System.Text;

namespace WebApi.Middlewares;

public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<LoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        var targetUrl = $"{context.Request.Method} {context.Request.Path}{context.Request.QueryString}";

        var requestBody = await ReadRequestBody(context);

        _logger.LogInformation("Request: IP={IPAddress}, URL={TargetUrl}, Body={RequestBody}", ipAddress, targetUrl, requestBody);

        var originalResponseBodyStream = context.Response.Body;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            stopwatch.Stop();

            var statusCode = context.Response.StatusCode;
            var elapsedTime = stopwatch.ElapsedMilliseconds;
            var responseBodyContent = await ReadResponseBody(responseBody);

            _logger.LogInformation(
                "Response: IP={IPAddress}, URL={TargetUrl}, StatusCode={StatusCode}, TimeElapsed={ElapsedTime}ms, Body={ResponseBodyContent}",
                ipAddress,
                targetUrl,
                statusCode,
                elapsedTime,
                responseBodyContent);

            await responseBody.CopyToAsync(originalResponseBodyStream);
        }
        finally
        {
            stopwatch.Stop();
        }
    }

    private static async Task<string> ReadRequestBody(HttpContext context)
    {
        context.Request.EnableBuffering();
        using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;
        return string.IsNullOrWhiteSpace(body) ? "[empty]" : body;
    }

    private static async Task<string> ReadResponseBody(Stream responseBody)
    {
        responseBody.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(responseBody).ReadToEndAsync();
        responseBody.Seek(0, SeekOrigin.Begin);
        return string.IsNullOrWhiteSpace(body) ? "[empty]" : body;
    }
}
