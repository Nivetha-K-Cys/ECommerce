using ECommerce.API.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Filters;
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler {
 public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct) {
  var expected=exception as CatalogException;
  var status=expected?.Status ?? 500;
  if(expected is not null) logger.LogWarning("Business request rejected with {StatusCode}; trace {TraceId}",status,context.TraceIdentifier);
  else logger.LogError("Unexpected {ExceptionType}; trace {TraceId}",exception.GetType().Name,context.TraceIdentifier);
  context.Response.StatusCode=status;
  var problem=new ProblemDetails {Status=status,Title=expected?.Message ?? "An unexpected error occurred."};
  problem.Extensions["traceId"]=context.TraceIdentifier;
  await context.Response.WriteAsJsonAsync(problem,options:null,contentType:"application/problem+json",cancellationToken:ct);
  return true;
 }
}
