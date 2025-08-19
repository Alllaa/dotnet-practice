using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace WebApplication1.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock) : base(options, logger, encoder, clock)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
               return Task.FromResult(AuthenticateResult.NoResult());
            }
            //var authHeader = Request.Headers["Authorization"].ToString();
            //if(!authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            //{
            //    return Task.FromResult(AuthenticateResult.Fail("Unkown scheme"));
            //}

            if (!AuthenticationHeaderValue.TryParse(Request.Headers["Authorization"], out var authHeader)){
                return Task.FromResult(AuthenticateResult.Fail("Unkown scheme"));
            }

            if(!authHeader.Scheme.Equals("Basics ", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Unkown scheme"));

            }
            var encodedCredentials = authHeader.Parameter;
            var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            var userNameAndPassword = decodedCredentials.Split(':');

            if (userNameAndPassword[0] != "admin" || userNameAndPassword[1] != "password") { 
                return Task.FromResult(AuthenticateResult.Fail("Invalid username or password"));
            }
            var indentity = new ClaimsIdentity(new Claim[] {
            new Claim(ClaimTypes.Name,userNameAndPassword[0]),
            new Claim(ClaimTypes.NameIdentifier,"1"),

            },"Basic");

            var principle = new ClaimsPrincipal(indentity);
            var ticket = new AuthenticationTicket(principle,"Basic");
            return Task.FromResult(AuthenticateResult.Success(ticket)); 
        }
    }
}
