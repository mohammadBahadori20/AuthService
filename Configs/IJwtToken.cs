using System.Security.Claims;
using AuthServiceProject.DTOs;

namespace AuthServiceProject.Configs;

public interface IJwtToken
{
    public TokenDto? GenerateJwtToken(ApplicationUser user);
    public List<Claim>? GetClaimsFromJwtToken(string jwtToken);

}