namespace AuthServiceProject.DTOs;

public class TokenDto
{
    public string JwtToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
}