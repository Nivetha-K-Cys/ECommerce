using System.Diagnostics;
namespace ECommerce.API.Filters;
public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger) {
 public async Task InvokeAsync(HttpContext context) {
  var start=Stopwatch.GetTimestamp();
  await next(context);
  logger.LogInformation("HTTP {Method} {Endpoint} returned {StatusCode} in {ElapsedMs:F1} ms; trace {TraceId}",context.Request.Method,context.GetEndpoint()?.DisplayName ?? "unmatched",context.Response.StatusCode,Stopwatch.GetElapsedTime(start).TotalMilliseconds,context.TraceIdentifier);
 }
}
