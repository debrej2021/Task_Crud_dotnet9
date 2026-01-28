using System.Text;
using Azure.Identity;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaskTracker.API.Middleware;
using TaskTracker.API.Services;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Infrastructure.Data;
using TaskTracker.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add Azure Key Vault configuration (only in production or when explicitly enabled)
var enableKeyVault = builder.Configuration.GetValue<bool>("EnableKeyVault", false);
if (enableKeyVault)
{
    var keyVaultUri = builder.Configuration["KeyVault:VaultUri"];
    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        try
        {
            builder.Configuration.AddAzureKeyVault(
                new Uri(keyVaultUri),
                new DefaultAzureCredential());
        }
        catch (Exception ex)
        {
            // Log the error but continue without Key Vault
            // Note: We can't access logger here as services aren't built yet
            Console.WriteLine($"Warning: Failed to connect to Azure Key Vault: {ex.Message}");
        }
    }
}

// Add services to the container
builder.Services.AddControllers(options =>
{
    // Limit model binding collection size
    options.MaxModelBindingCollectionSize = 100;
});

// Configure request size limits
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10_485_760; // 10 MB
    options.ValueLengthLimit = 100_000; // 100 KB
    options.ValueCountLimit = 100;
});

// Configure Kestrel request limits
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10_485_760; // 10 MB
    options.Limits.MaxRequestHeadersTotalSize = 32_768; // 32 KB
    options.Limits.MaxRequestLineSize = 8_192; // 8 KB
});

// Configure Rate Limiting
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("RateLimiting"));
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

// Configure Database
// Note: Reading from SQLConnectionStrings:DefaultConnection to match Azure Key Vault secret name
var connectionString = builder.Configuration["SQLConnectionStrings:DefaultConnection"] 
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repositories
builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TaskTracker.Infrastructure.Interfaces.ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// Configure Authorization Policies
builder.Services.AddAuthorization(options =>
{
    // Policy: Require tasks.read permission
    options.AddPolicy(TaskTracker.Domain.Constants.Policies.RequireTasksRead, policy =>
        policy.RequireClaim("permission", TaskTracker.Domain.Constants.Permissions.TasksRead));

    // Policy: Require tasks.write permission
    options.AddPolicy(TaskTracker.Domain.Constants.Policies.RequireTasksWrite, policy =>
        policy.RequireClaim("permission", TaskTracker.Domain.Constants.Permissions.TasksWrite));

    // Policy: Require tasks.delete permission
    options.AddPolicy(TaskTracker.Domain.Constants.Policies.RequireTasksDelete, policy =>
        policy.RequireClaim("permission", TaskTracker.Domain.Constants.Permissions.TasksDelete));

    // Policy: Require Admin role
    options.AddPolicy(TaskTracker.Domain.Constants.Policies.RequireAdminRole, policy =>
        policy.RequireRole(TaskTracker.Domain.Enums.UserRole.Admin.ToString()));
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});
// 🔖 CHANGE: Proper health check separation (liveness vs readiness)
builder.Services.AddHealthChecks()

    // Liveness: app is running
    .AddCheck(
        "self",
        () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(),
        tags: new[] { "live" })

    // Readiness: DB must be reachable
    .AddSqlServer(
        connectionString,
        name: "sqlserver",
        timeout: TimeSpan.FromSeconds(5),
        tags: new[] { "ready" });


// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Task Tracker API",
        Version = "v1",
        Description = "A RESTful API for managing tasks with user authentication",
        Contact = new OpenApiContact
        {
            Name = "Task Tracker Team",
            Email = "support@tasktracker.com"
        }
    });

    // Configure JWT authentication in Swagger
   c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Description = "Enter: Bearer {your JWT token}",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Type = SecuritySchemeType.Http,
    Scheme = "Bearer",
    BearerFormat = "JWT"
});

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();
// Add Correlation ID middleware early in the pipeline
app.UseMiddleware<CorrelationIdMiddleware>();
// Configure the HTTP request pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Add security headers
app.UseMiddleware<SecurityHeadersMiddleware>();

// Add HSTS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Add Rate Limiting middleware
app.UseIpRateLimiting();

// Configure CORS early in the pipeline
app.UseCors("AllowAngularApp");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Tracker API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at app root
    });
}

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// Map health check endpoints
// 🔖 CHANGE: Map liveness endpoint (no dependencies)
app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

// 🔖 CHANGE: Map readiness endpoint (DB, external deps)
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});


// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.Run();
