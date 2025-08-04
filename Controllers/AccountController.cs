using AuthServiceProject.DTOs;
using AuthServiceProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AuthServiceProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly ILogger<AccountController> _logger;
    private readonly IAccountService _accountService;

    public AccountController(ILogger<AccountController> logger, IAccountService accountService)
    {
        _logger = logger;
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> PostUserRegistration(RegisterDto registerDto)
    {
        _logger.LogInformation("In {className}.{methodName} for registering the user", nameof(AccountController),
            nameof(PostUserRegistration));

        string? message = await _accountService.PostUserRegistration(registerDto);
        return Ok(message);
    }

    [HttpPost("login")]
    public async Task<ActionResult<SuccessAuthenticationResponse>> PostLoginUser(LoginDto loginDto)
    {
        _logger.LogInformation("In {className}.{methodName} for logging the user", nameof(AccountController),
            nameof(PostLoginUser));

        var successAuthenticationResponse = await _accountService.LoginUser(loginDto);
        if (successAuthenticationResponse.Username.IsNullOrEmpty())
        {
            return Unauthorized(new { status = 401, errorMessage = "invalid credentials" });
        }

        return Ok(successAuthenticationResponse);
    }

    [HttpGet("get_new_jwt_token")]
    public async Task<ActionResult<TokenDto>> GenerateJwtToken(TokenDto tokens)
    {
        _logger.LogInformation("In {className}.{methodName} for generating JWT tokens base on refresh tokens.", nameof(AccountController),
            nameof(GenerateJwtToken));
        
        if (tokens.JwtToken.IsNullOrEmpty() || tokens.RefreshToken.IsNullOrEmpty())
        {
            _logger.LogError("Invalid tokens, the refresh and JWT tokens cannot be empty");
            return Problem(
                statusCode: 400,
                title: "bad request",
                detail: "The refresh token and JWT token cannot be null"
                );
        }

        TokenDto newTokens = await _accountService.GenerateTheJwtAndRefreshTokens(tokens);
        if (newTokens.JwtToken.IsNullOrEmpty() || newTokens.RefreshToken.IsNullOrEmpty())
        {
            _logger.LogError("Invalid tokens, the refresh and JWT tokens cannot be empty");

            return Problem(
                statusCode: 500,
                title:"Invalid tokens",
                detail:"An error occured when creating new tokens"
                );
        }

        return Ok(newTokens);
    }

    [HttpGet]
    public async Task<IActionResult> EmailConfirmation([FromQuery] string userId, [FromQuery] string token)
    {
        _logger.LogInformation("In {className}.{methodName} for confirming user`s account.", nameof(AccountController),
            nameof(EmailConfirmation));

        bool result = await _accountService.EmailConfirmation(userId, token);
        if (result)
        {
            return Ok("Email confirmed successfully.");
        }

        _logger.LogError("Invalid or expired confirmation token");
        return Problem(
            statusCode:400,
            title:"Bad request",
            detail:"Invalid or expired confirmation token."
            );
    }

    public async Task<bool> IsEmailAvailable(string? email)
    {
        return await _accountService.IsEmailAvailable(email);
    }

    public async Task<bool> IsPhoneNumberAvailable(string? phoneNumber)
    {
        return await _accountService.IsPhoneNumberAvailable(phoneNumber);
    }
}