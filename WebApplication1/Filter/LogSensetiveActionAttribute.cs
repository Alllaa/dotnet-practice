using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using System.Text.Json;

namespace WebApplication1.Filter
{
    public class LogSensetiveActionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine($"Sensitive action excuted !!!!!!!");
        }
    }
}
