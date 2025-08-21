using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using api.Interfaces;
using Lionsgate_setup.src.model.User;

namespace ITM.Middleware
{
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public SessionMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
        {
            _next = next;
            _scopeFactory = scopeFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Cookies.TryGetValue("AuthToken", out var sessionId))
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var loginRepository = scope.ServiceProvider.GetRequiredService<ILoginRepository>();
                    var userType = await loginRepository.GetUserRoleBySessionId(sessionId);
                    if (userType != null)
                    {
                        context.Items["UserType"] = userType;
                    }
                }
            }

            await _next(context);
        }
    }
}