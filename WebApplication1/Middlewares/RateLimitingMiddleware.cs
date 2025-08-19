namespace WebApplication1.Middlewares
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate next;
        private static int _counter = 0;
        private static DateTime _lastRequestDate = DateTime.Now;
        public RateLimitingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            _counter++;
            if (DateTime.Now.Subtract(_lastRequestDate).Seconds > 10)
            {
                _counter = 1;
                _lastRequestDate = DateTime.Now;
                await next(context);
            }
            else
            {
                if (_counter > 5)
                {
                    _lastRequestDate = DateTime.Now;
                    context.Response.WriteAsync("Rate limit exceeded");

                }
                else
                {
                    _lastRequestDate = DateTime.Now;
                    await next(context);
                }
            }
        }
    }
}
