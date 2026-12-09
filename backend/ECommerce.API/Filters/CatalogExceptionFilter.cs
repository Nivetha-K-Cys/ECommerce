using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace ECommerce.API.Filters;
public class CatalogExceptionFilter : IExceptionFilter {
 public void OnException(ExceptionContext context) { if(context.Exception is CatalogException ex) { context.Result=new ObjectResult(new ProblemDetails { Status=ex.Status, Title=ex.Message }) { StatusCode=ex.Status }; context.ExceptionHandled=true; } }
}
