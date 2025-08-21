using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using api.Interfaces;
using ITM.Interfaces;
using ITM.Repository;
namespace src.Middleware
{
    public class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly ILoginRepository _loginRepository;
        public SessionAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ILoginRepository loginRepository) : base(options, logger, encoder)
        {
            _loginRepository = loginRepository;
        }
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                var sessionId = Context.Request.Cookies["SessionId"];
                var userType = sessionId != null ? await _loginRepository.GetUserRoleBySessionId(sessionId) : null;

                if (userType == null)
                {
                    return AuthenticateResult.NoResult();
                }

                var claims = new List<Claim> {
                    new Claim("UserType", userType.ToString()),
                };

                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch (Exception)
            {
                return AuthenticateResult.NoResult();
            }
        }
    }
}