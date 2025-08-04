using System.Data;
using System.Security.Claims;
using AuthServiceProject.Configs;
using AuthServiceProject.CustomExceptions;
using AuthServiceProject.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace AuthServiceProject.Services;

public class AccountService : IAccountService
{
    private readonly ILogger<AccountService> _logger;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IEmailService _emailService;
    private readonly IJwtToken _jwtTokenGenerator;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly LinkGenerator _linkGenerator;

    public AccountService(ILogger<AccountService> logger, UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager, IJwtToken jwtTokenGenerator,
        SignInManager<ApplicationUser> signInManager, LinkGenerator linkGenerator, IEmailService emailService)
    {
        _logger = logger;
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _signInManager = signInManager;
        _linkGenerator = linkGenerator;
        _emailService = emailService;
    }

    public async Task<string> PostUserRegistration(RegisterDto registerDto)
    {
        _logger.LogInformation("in {className}.{methodName} for registering the user.", nameof(AccountService),
            nameof(PostUserRegistration));
        var user = new ApplicationUser()
        {
            Email = registerDto.Email,
            UserName = registerDto.Email,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            PhoneNumber = registerDto.PhoneNumber
        };

        var usersBaseOnPhoneNumber = _userManager.Users.Where(u => u.PhoneNumber == registerDto.PhoneNumber).ToList();

        if (!usersBaseOnPhoneNumber.IsNullOrEmpty())
        {
            _logger.LogError("User creation failed for {phoneNumber}: duplicate phone number", registerDto.PhoneNumber);
            throw new DuplicateNameException("Duplicate phone number encountered.");
        }

        var usersBaseOnUsername = _userManager.Users.Where(u => u.UserName == registerDto.Email).ToList();

        if (!usersBaseOnUsername.IsNullOrEmpty())
        {
            _logger.LogError("User creation failed for {email}: duplicate email address", registerDto.Email);
            throw new DuplicateNameException("Duplicate email address encountered.");
        }

        IdentityResult result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            var passwordErrors = result.Errors
                .Where(e => e.Code.StartsWith("Password")) // Filter password-related errors
                .ToList();

            if (passwordErrors.Any())
            {
                var errorMessages = string.Join(", ", passwordErrors.Select(e => e.Description));
                _logger.LogWarning("Password validation failed: {Errors}", errorMessages);
                throw new WeakPasswordException($"Password requirements not met: {errorMessages}");
            }
            else
            {
                // Other errors (e.g., database issues)
                var otherErrors = string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
                _logger.LogError("User creation failed (internal error): {Errors}", otherErrors);
                throw new InvalidOperationException($"User creation failed: {otherErrors}");
            }
        }

        string? tokenValidator = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        string baseUrl = "https://localhost:7215"; 
        var confirmationLink = _linkGenerator.GetPathByAction(
            action: "EmailConfirmation",
            controller: "Account",
            values: new { userId = user.Id, token = tokenValidator }
        );

        string? body = $"email confirmation: <a href='{baseUrl}{confirmationLink}'>Click Here</a>";
        await _emailService.SendEmailAsync(user.Email, "Email confirmation", body);

        return "The registration was successful. check you emails to confirm your account";
    }


    public async Task<SuccessAuthenticationResponse> LoginUser(LoginDto loginDto)
    {
        _logger.LogInformation("In {className}.{methodName} for logging the user", nameof(AccountService),
            nameof(LoginUser));

        SignInResult result =
            await _signInManager.PasswordSignInAsync(loginDto.Username, loginDto.Password, false, false);
        if (!result.Succeeded)
        {
            _logger.LogWarning("failed to authenticate the user. username: {username}", loginDto.Username);
            return new SuccessAuthenticationResponse();
        }

        var user = await _userManager.FindByEmailAsync(loginDto.Username);

        return new SuccessAuthenticationResponse()
        {
            Username = loginDto.Username,
            Tokens = _jwtTokenGenerator.GenerateJwtToken(user!)
        };
    }

    public async Task<TokenDto> GenerateTheJwtAndRefreshTokens(TokenDto tokens)
    {
        List<Claim>? claims = _jwtTokenGenerator.GetClaimsFromJwtToken(tokens.JwtToken);
        var userId = claims.Find(claim => claim.Type == "sub").Value;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("failed to regenerate tokens for {username}", user.UserName);
            throw new InvalidUserDetailsException("The user does not exist.");
        }

        if (user.RefreshToken != tokens.RefreshToken)
        {
            throw new InvalidRefreshTokenException($"The user with {user.Id} id has invalid refresh token");
        }

        if (user.TokenExpiration <= DateTime.UtcNow)
        {
            _logger.LogWarning("refresh token expiration : {expirationTIme}", user.TokenExpiration);
            throw new SecurityTokenExpiredException("The refresh token has been already expired");
        }

        TokenDto? newTokens = _jwtTokenGenerator.GenerateJwtToken(user);
        if (newTokens.JwtToken.IsNullOrEmpty() || newTokens.RefreshToken.IsNullOrEmpty())
        {
            return new TokenDto();
        }

        user.RefreshToken = newTokens.RefreshToken;
        return newTokens;
    }

    public async Task<bool> EmailConfirmation(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        IdentityResult result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }


    public async Task<bool> IsPhoneNumberAvailable(string? phoneNumber)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);

        return user == null;
    }

    public async Task<bool> IsEmailAvailable(string? email)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        return user == null;
    }
}