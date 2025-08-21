using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using ITM.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ITM.Middleware
{
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SessionMiddleware> _logger;
        private readonly string[] _excludedPaths = { "/api/account/login", "/api/account/register" };

        public SessionMiddleware(
            RequestDelegate next,
            IServiceScopeFactory scopeFactory,
            ILogger<SessionMiddleware> logger)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Skip session validation for excluded paths
                if (_excludedPaths.Any(p => context.Request.Path.StartsWithSegments(p)))
                {
                    await _next(context);
                    return;
                }

                if (!context.Request.Cookies.TryGetValue("SessionId", out var sessionId))
                {
                    _logger.LogWarning("No session cookie found");
                    await HandleInvalidSession(context);
                    return;
                }

                using (var scope = _scopeFactory.CreateScope())
                {
                    var sessionService = scope.ServiceProvider.GetRequiredService<ISessionService>();
                    var (isValid, userType) = await sessionService.ValidateAndGetSession(sessionId);

                    if (!isValid || userType == null)
                    {
                        _logger.LogWarning($"Invalid session: {sessionId}");
                        await HandleInvalidSession(context);
                        return;
                    }

                    // Set user context information
                    context.Items["UserType"] = userType;
                    context.Items["SessionId"] = sessionId;

                    // Extend session if needed
                    await ExtendSessionIfNeeded(context, sessionService, sessionId);
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing session middleware");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }
        }

        private async Task HandleInvalidSession(HttpContext context)
        {
            // Clear authentication cookie
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Clear session cookie
            context.Response.Cookies.Delete("SessionId");

            if (IsApiRequest(context))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Invalid or expired session" });
            }
            else
            {
                context.Response.Redirect("/api/account/login");
            }
        }

        private async Task ExtendSessionIfNeeded(HttpContext context, ISessionService sessionService, string sessionId)
        {
            // Extend session if less than 5 minutes remaining
            var session = await sessionService.GetSessionById(sessionId);
            if (session?.SessionEnd < DateTime.UtcNow.AddMinutes(5))
            {
                await sessionService.ExtendSession(sessionId);
                _logger.LogInformation($"Extended session: {sessionId}");
            }
        }

        private bool IsApiRequest(HttpContext context)
        {
            return context.Request.Path.StartsWithSegments("/api") &&
                   !context.Request.Path.StartsWithSegments("/api/account/login") &&
                   !context.Request.Path.StartsWithSegments("/api/account/register");
        }
    }

    // Extension method to easily add the middleware
    public static class SessionMiddlewareExtensions
    {
        public static IApplicationBuilder UseSessionValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SessionMiddleware>();
        }
    }
}