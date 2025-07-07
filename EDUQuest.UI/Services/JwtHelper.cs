 using System.IdentityModel.Tokens.Jwt;
 using System.Security.Claims;

namespace EDUQuest.UI.Services
{
    public static class JwtHelper
    {
        public static int? GetUserId(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var userIdClaim = jwt.Claims.FirstOrDefault(c =>
                c.Type == "sub" || c.Type == "nameid" || c.Type == ClaimTypes.NameIdentifier);

            return userIdClaim != null && int.TryParse(userIdClaim.Value, out var id)
                ? id
                : null;
        }


        public static string? GetEmail(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
        }

        public static string? GetRole(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;
        }
    }

}
