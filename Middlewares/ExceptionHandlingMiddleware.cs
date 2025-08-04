using System.Data;
using AuthServiceProject.CustomExceptions;
using Microsoft.IdentityModel.Tokens;

namespace AuthServiceProject.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidUserDetailsException ex)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new
                { status = 401, errorMessage = ex.Message });
        }
        catch (SecurityTokenExpiredException ex)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new
                { status = 401, errorMessage = ex.Message });
        }
        catch (InvalidRefreshTokenException ex)
        {

            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(new { title = "bad request", status = 400, error = ex.Message });
        }
        catch (WeakPasswordException ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(new { title = "bad request", status = 400, error = ex.Message });
        }
        catch (DuplicateNameException ex)
        {
            context.Response.StatusCode = 409;
            await context.Response.WriteAsJsonAsync(new { title = "conflict", status = 409, error = ex.Message });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { title = "internal server error", status = 500, error = ex.Message });
        }
    }
}