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
DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddCloudflareApiClient(builder.Configuration);
builder.Services.AddCloudflareR2Client(builder.Configuration);
builder.Services.AddScoped<IMediaUploadService,MediaUploadService>();
builder.Services.AddDbContext<AppDbContext>(options=>
    options.UseNpgsql(connectionString));
builder.Services.AddAuthentication("Bearer").AddJwtBearer(o =>
{
    var Key = Environment.GetEnvironmentVariable("JWT_KEY");
    var Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
    var Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
    o.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidIssuer = Issuer,
        ValidAudience=Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
        ValidateIssuer = !string.IsNullOrWhiteSpace(Issuer),
        ValidateAudience= !string.IsNullOrWhiteSpace(Audience),
        ValidateLifetime=true,
        ValidateIssuerSigningKey=true,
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
builder.Services.AddScoped<IUserDbService,UserDbService>();
builder.Services.AddScoped<IPurchaseDbService,PurchaseDbService>();




builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

