using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace WebApplication1.Filter
{
    public class LogActivityFilter : IActionFilter, IAsyncActionFilter
    {
        private readonly ILogger<LogActivityFilter> logger;

        public LogActivityFilter(ILogger<LogActivityFilter> logger)
        {
            this.logger = logger;
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            logger.LogInformation($"Action {context.ActionDescriptor.DisplayName} finished excution on controller {context.Controller} ");

        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            logger.LogInformation($"Executing action {context.ActionDescriptor.DisplayName} on controller {context.Controller} with arguments {JsonSerializer.Serialize(context.ActionArguments)}");

        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            logger.LogInformation($"(Async) Executing action {context.ActionDescriptor.DisplayName} on controller {context.Controller} with arguments {JsonSerializer.Serialize(context.ActionArguments)}");

             await next();
            logger.LogInformation($"(Async)Action {context.ActionDescriptor.DisplayName} finished excution on controller {context.Controller} ");

        }
    }
}
