using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthServiceProject.DTOs;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

namespace AuthServiceProject.Configs;

public class JwtTokenImpl : IJwtToken
{
    private readonly ILogger<JwtTokenImpl> _logger;
    private readonly IConfiguration _configuration;

    public JwtTokenImpl(ILogger<JwtTokenImpl> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public TokenDto? GenerateJwtToken(ApplicationUser user)
    {
        _logger.LogInformation("in {className}.{methodName} for creating new JWT token", nameof(JwtTokenImpl),
            nameof(GenerateJwtToken));

        DateTime expiration = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:EXPIRATION_DURATION"]));

        Claim[] claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
            new Claim(ClaimTypes.Email, user.Email!)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtKey"]));
        var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var jwtToken = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );
        var tokenHandler = new JwtSecurityTokenHandler();

        return new TokenDto()
        {
            JwtToken = tokenHandler.WriteToken(jwtToken),
            RefreshToken = GenerateRefreshToken()
        };
    }

    //primly used when we want to generate a new JWT token by validating both refresh token and given jwt token.
    public List<Claim>? GetClaimsFromJwtToken(string jwtToken)
    {
        _logger.LogInformation("In {className}.{methodName} for accessing the claims of the JWT token",
            nameof(JwtTokenImpl), nameof(GetClaimsFromJwtToken));

        var tokenValidationParameters = new TokenValidationParameters()
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = false, // since the token is already expired.
            ValidateIssuerSigningKey = true,
            ValidAudience = _configuration["Jwt:Audience"],
            ValidIssuer = _configuration["Jwt:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtKey"]))
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        tokenHandler.ValidateToken(jwtToken, tokenValidationParameters, out var securityToken);

        //The authentication successes when securityToken object downcasts sto JwtSecurityToken
        if (securityToken is not JwtSecurityToken jwtSecurityToken)
        {
            _logger.LogWarning("An error occured when validating user`s JWT token");
            throw new SecurityTokenException("The given JWT token is not valid.");
        }

        return jwtSecurityToken.Claims.ToList();
    }


    private string? GenerateRefreshToken()
    {
        byte[] bytes = new byte[64];
        var randomNumberGenerator = RandomNumberGenerator.Create();
        randomNumberGenerator.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}