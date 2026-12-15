using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.Services.AuthServices;
using AddisEats.Api.Services.UserServices;
using AddisEats.Api.Services.FileService;
using AddisEats.Api.Services.NotificationService;
using AddisEats.Api.Services.HubNotificationsServices;
using AddisEats.Api.Middelware;
using System.Reflection;
using System.IO;
using Microsoft.OpenApi;
using AddisEats.Api.Configuration;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Hubs;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AddisEats.Api.Services.AiServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;

    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{ 
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "V1",
        Description = "Ordering and delivery API for restaurant in Addis Ababa" 
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your Jwt token only (without the 'bearer' prefix)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddScoped<IMenuItemService, MenuItemService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderService, OrderServices>();
builder.Services.AddScoped<IFileStorage, FileStorage>();

builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<EmailTemplateRenderer>();
builder.Services.AddScoped<OrderConfirmationEmailService>();

builder.Services.AddScoped<OrderNotifier>();

builder.Services.AddSingleton<IEmailQueue, EmailQueue>();
builder.Services.AddHostedService<EmailBackgroundWorker>();



////////////
var thePhoneNumber = builder.Configuration.GetValue<string>("data:Contact:Phone");
Console.WriteLine($"The phone number is: {thePhoneNumber}");
////////////
///

// Adding CORS CONFIG
//builder.Services.AddCors(options =>
//    options.AddPolicy("frontend", policy =>
//        policy.WithOrigins("http://localhost:3000")   // Vite
//              .AllowAnyHeader()
//              .AllowAnyMethod()));

var allowedOrigins = builder.Configuration.GetSection("Allowed Origins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddPolicy("frontend", policy =>

        policy.WithOrigins(allowedOrigins)
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .AllowAnyHeader()));


builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<DemoUserService>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey))
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedCustomer", policy =>
    {
        policy.RequireRole("Customer");
        policy.RequireClaim("IsVerified", "true");
    });

    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10 MB
});

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromSeconds(1);
        limiter.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("orders", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromSeconds(1);
        limiter.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("restaurants", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromSeconds(1);
        limiter.QueueLimit = 0;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = (context, cancellationToken) =>
    {
        context.HttpContext.Response.Headers["Retry-After"] = "60";
        return ValueTask.CompletedTask;
    };
});

var geminiApiKey = builder.Configuration["Gemini:ApiKey"];
builder.Services.AddHttpClient<IAiServices, AiServices>(client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.Add("X-Goog-Api-Key", geminiApiKey);
});

var app = builder.Build();

// Custom MiddelWare
app.Use(async (context, next) =>
{
    Console.WriteLine("The Request is coming in.");

    await next(context);

    Console.WriteLine("The Request is going out.");
});

if(!app.Environment.IsDevelopment())
{
    app.UseHsts();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("frontend");

app.UseMiddleware<SecurityHeadersMiddelware>();

app.UseMiddleware<CorrelationIdMiddelware>();

app.UseMiddleware<RequestTimingMiddelware>();

app.UseRateLimiter();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapHub<OrderHub>("/hubs/orders");

app.MapControllers();

app.Run();
