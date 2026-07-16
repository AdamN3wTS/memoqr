using api.Data;
using api.DbServices;
using api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using api.Models;
using Cloudflare.NET.Core;
using Cloudflare.NET.R2;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddCloudflareApiClient(builder.Configuration);
builder.Services.AddCloudflareR2Client(builder.Configuration);
builder.Services.AddScoped<IMediaUploadService,MediaUploadService>();
builder.Services.AddDbContext<AppDbContext>(options=>
    options.UseNpgsql(connectionString));

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
})
.AddGoogle(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("GOOGLE_SECRET_KEY");
    options.CallbackPath = "/auth/google-callback";
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.ClaimActions.MapJsonKey("urn:google:picture", "picture");
})
.AddJwtBearer(o =>
{
    var Key = Environment.GetEnvironmentVariable("JWT_KEY");
    var Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
    var Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = Issuer,
        ValidAudience = Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key!)),
        ValidateIssuer = !string.IsNullOrWhiteSpace(Issuer),
        ValidateAudience = !string.IsNullOrWhiteSpace(Audience),
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero
    };
    o.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"JWT Validation Failed: {context.Exception.GetType().Name} - {context.Exception.Message}");
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<IRefreshTokenDbService,RefreshTokenDbService>();
builder.Services.AddScoped<IUserDbService,UserDbService>();
builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<IMediaService,MediaService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IEventDbService,EventDbService>();
builder.Services.AddScoped<IPackageDbService,PackageDbService>();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IMediaDbService,MediaDbService>();

builder.Services.AddScoped<IUserDbService,UserDbService>();
builder.Services.AddScoped<IPackageService,PackageService>();

builder.Services.AddScoped<IPurchaseDbService,PurchaseDbService>();

builder.Services.AddScoped<IUserAgentService,UserAgentService>();
builder.Services.AddScoped<IUserAgentDbService,UserAgentDbService>();




builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(builder => builder
    .WithOrigins("http://localhost:3000")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials());
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

