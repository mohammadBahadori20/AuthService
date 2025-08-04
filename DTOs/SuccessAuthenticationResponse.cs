namespace AuthServiceProject.DTOs;

public class SuccessAuthenticationResponse
{
    public string? Username { get; set; } = "";
    public TokenDto? Tokens { get; set; } = null;
    
}