using AuthServiceProject.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceProject.Services;

public interface IAccountService
{
    public Task<bool> IsEmailAvailable(string? email);
    
    public Task<bool> IsPhoneNumberAvailable(string? email);

    public Task<string> PostUserRegistration(RegisterDto registerDto);

    public Task<SuccessAuthenticationResponse> LoginUser(LoginDto loginDto);
    
    public Task<bool> EmailConfirmation(string userId, string token);

    public Task<TokenDto> GenerateTheJwtAndRefreshTokens(TokenDto tokens);
}