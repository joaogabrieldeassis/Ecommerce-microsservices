namespace EShop.Cart.TestShared;

public static class HttpContextAccessorFactory
{
    public static IHttpContextAccessor Create(Guid userId)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        return new HttpContextAccessor { HttpContext = httpContext };
    }
}
