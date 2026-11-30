using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace TareasApi
{
    public class DevAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public DevAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, 
            ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock) : base(options, logger, encoder, clock)
        {
        }
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("Authorization", out var value)|| value != "Bearer dev")
            {
                return Task.FromResult(AuthenticateResult.Fail("Token Invalid"));
            }
            //var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name,"dev")]);
            var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "dev")], "Dev");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Dev");

            return Task.FromResult(AuthenticateResult.Success(ticket));

        }
    }
}
