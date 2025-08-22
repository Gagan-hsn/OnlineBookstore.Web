using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace OnlineBookstore.Web.Filters
{
    public class LoggingFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
            => Debug.WriteLine($"[LOG] Executing {context.ActionDescriptor.DisplayName}");

        public void OnActionExecuted(ActionExecutedContext context)
            => Debug.WriteLine($"[LOG] Executed {context.ActionDescriptor.DisplayName}");
    }
}
