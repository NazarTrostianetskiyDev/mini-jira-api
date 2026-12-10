using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MiniJiraApi.Application.Abstractions.Authentication;
using MiniJiraApi.Application.Common;

namespace MiniJiraApi.API.Authentication;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public Guid GetUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        
        if (httpContext == null)
        {
            throw new UnauthorizedException("HTTP context is not available.");
        }
        
        string? sub = httpContext.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrEmpty(sub))
        {
            throw new UnauthorizedException("Authentication is required.");
        }

        if (!Guid.TryParse(sub, out var userId))
        {
            throw new UnauthorizedException("Authentication is required.");
        }
        
        return userId;
    }
    
}