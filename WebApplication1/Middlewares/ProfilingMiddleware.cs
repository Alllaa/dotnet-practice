using System.Diagnostics;

namespace WebApplication1.Middlewares
{
    public class ProfilingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ProfilingMiddleware> logger;

        public  ProfilingMiddleware(RequestDelegate next,ILogger<ProfilingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

    public async Task Invoke(HttpContext context)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            await next(context);
            stopWatch.Stop();
            logger.LogInformation($"Request `{context.Request.Path}` took `{stopWatch.ElapsedMilliseconds}`");

        }

    }
}
