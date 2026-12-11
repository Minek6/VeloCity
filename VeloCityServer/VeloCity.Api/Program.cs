using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json.Serialization;
using System.Security.Claims;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Common.Services.Currency;
using VeloCity.Api.Common.Services.Qr;
using VeloCity.Api.Infrastructure.Behaviors;
using VeloCity.Api.Infrastructure.Identity;
using VeloCity.Api.Infrastructure.Middleware;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Common.Services.Routing;

var builder = WebApplication.CreateBuilder(args);

// register jwt service
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdClaim = context.Principal?
                    .FindFirstValue(
                        ClaimTypes.NameIdentifier);

                var tokenRole = context.Principal?
                    .FindFirstValue(ClaimTypes.Role);

                if (!int.TryParse(userIdClaim, out var userId))
                {
                    context.Fail("Invalid user ID.");
                    return;
                }

                var db = context.HttpContext.RequestServices
                    .GetRequiredService<ApplicationDbContext>();

                var user = await db.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new
                    {
                        u.IsActive,
                        u.Role
                    })
                    .FirstOrDefaultAsync(
                        context.HttpContext.RequestAborted);

                if (user is null || !user.IsActive)
                {
                    context.Fail("User account is inactive.");
                    return;
                }

                if (user.Role.ToString() != tokenRole)
                {
                    context.Fail("User permissions have changed.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

// register postgres Entity framework service
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

// register Swagger with Authorization
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "VeloCity API",
            Version = "v1"
        });

    options.AddSecurityDefinition("bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter the Bearer Authorization string"
        });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});
// register MediatR
builder.Services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); });

// register CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// make API lower case
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

// user service
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();
builder.Services.AddSingleton<TicketQrService>();

builder.Services.AddHttpClient<
    IOsrmRoutingService,
    OsrmRoutingService>(client =>
{
    var baseUrl = builder.Configuration["Osrm:BaseUrl"]
        ?? throw new InvalidOperationException(
            "Brak konfiguracji Osrm:BaseUrl.");

    client.BaseAddress = new Uri(baseUrl);

    client.Timeout = TimeSpan.FromSeconds(60);
});

WebApplication app = builder.Build();

app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
