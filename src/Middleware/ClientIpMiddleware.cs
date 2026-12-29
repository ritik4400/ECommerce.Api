// Middleware/ClientIpMiddleware.cs
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Api.Middleware;

public class ClientIpMiddleware(RequestDelegate next, IConfiguration config)
{
    private readonly byte[]? _secret = config["Proxy:Secret"] is { Length: >= 32 } value
        ? Encoding.UTF8.GetBytes(value)
        : null;

    public Task InvokeAsync(HttpContext context)
    {
        var sent = Encoding.UTF8.GetBytes(context.Request.Headers["X-Proxy-Secret"].ToString());

        if (_secret is not null &&
            CryptographicOperations.FixedTimeEquals(sent, _secret) &&
            IPAddress.TryParse(context.Request.Headers["X-Client-IP"].ToString(), out var ip))
        {
            context.Connection.RemoteIpAddress = ip;
        }

        return next(context);
    }
}