namespace TaskTracker.API.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // X-Frame-Options: Prevent clickjacking
        context.Response.Headers.Append("X-Frame-Options", "DENY");
        
        // X-Content-Type-Options: Prevent MIME sniffing
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        
        // X-XSS-Protection: Enable XSS protection
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
        
        // Referrer-Policy: Control referrer information
        context.Response.Headers.Append("Referrer-Policy", "no-referrer");
        
        // Content-Security-Policy: Prevent XSS and injection attacks
        context.Response.Headers.Append("Content-Security-Policy", 
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self' 'unsafe-inline'; " +
            "img-src 'self' data: https:; " +
            "font-src 'self'; " +
            "connect-src 'self'; " +
            "frame-ancestors 'none';");
        
        // Permissions-Policy: Control browser features
        context.Response.Headers.Append("Permissions-Policy", 
            "geolocation=(), " +
            "microphone=(), " +
            "camera=(), " +
            "payment=(), " +
            "usb=()");
        
        await _next(context);
    }
}


