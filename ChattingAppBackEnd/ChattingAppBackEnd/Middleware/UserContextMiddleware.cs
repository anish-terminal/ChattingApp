namespace ChattingAppBackEnd.Middleware
{
    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public UserContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var email = context.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(email))
            {
                context.Items["UserEmail"] = email;
                context.Items["UserId"] = userId;
            }

            await _next(context);
        }
    }
}
