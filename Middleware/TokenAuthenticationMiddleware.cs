using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

public class TokenAuthenticationMiddleware
{
  private readonly RequestDelegate _next;
  private readonly ILogger<TokenAuthenticationMiddleware> _logger;

  public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
  {
    _next = next;
    _logger = logger;
  }

  public async Task Invoke(HttpContext context)
  {
    var token = context.Request.Headers["Authorization"].ToString();

    if (string.IsNullOrEmpty(token) || !IsValidToken(token))
    {
      _logger.LogWarning("Unauthorized access attempt.");
      context.Response.StatusCode = StatusCodes.Status401Unauthorized;
      await context.Response.WriteAsync("Unauthorized");
      return;
    }

    await _next(context);
  }

  private bool IsValidToken(string token)
  {
    // Dummy token validation logic
    return token == "Bearer valid-token";
  }
}