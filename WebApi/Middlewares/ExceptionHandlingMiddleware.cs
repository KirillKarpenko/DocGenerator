using System.Net;
using BusinessLogic.Validation;

namespace WebApi.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (UnauthorizedException ex)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            var message = ex.Message;
            await httpContext.Response.WriteAsync(message);
            LogException(ex);
        }
        catch (ForbiddenException ex)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            var message = ex.Message;
            await httpContext.Response.WriteAsync(message);
            LogException(ex);
        }
        catch (NotFoundException ex)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
            var message = ex.Message;
            await httpContext.Response.WriteAsync(message);
            LogException(ex);
        }
        catch (ServiceException ex)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            var message = ex.Message;
            await httpContext.Response.WriteAsync(message);
            LogException(ex);
        }
    }

    private void LogException(Exception ex)
    {
        _logger.LogError(
            "Exception: Type={ExceptionType}, Message={Message}, InnerException={InnerException}, StackTrace={StackTrace}",
            ex.GetType().Name,
            ex.Message,
            ex.InnerException?.Message,
            ex.StackTrace);
    }
}
