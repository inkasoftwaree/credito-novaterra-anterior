using Microsoft.AspNetCore.Mvc.Filters;

namespace Mozo.Comun.Implement.Mvc;

public class MvcFilterResult : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        //IActionResult dd = context.Result;
        await next();
    }
}