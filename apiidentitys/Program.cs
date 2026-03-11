using IdentityApi.Data;
using IdentityApi.Services;
using IdentityApi.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenGenerator, TokenGenerator>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.Configure<JwtOptions>(
//    builder.Configuration.GetSection("Jwt")
//    );

var JwtOptions = builder.Configuration.GetSection("Jwt");

if (string.IsNullOrWhiteSpace(JwtOptions?.Key))
{
    new InvalidOperationException("Jwt Key si not configured. Please set key in appsttings.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(Options =>
{
    //dev product false
    Options.IncludeErrorDetails = true;

    Options.MapInboundClaims = false;

    Options.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = JwtOptions?.GetValue<string>("Issuer"), ValidateAudience = true, ValidAudience = JwtOptions?.GetValue<string>("Audience"), ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions?.GetValue<string>("Key"))), ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = "role", NameClaimType = "name" };
});

builder.Services.AddDbContext<APIDbContext>(option =>
{
    //var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? builder.Configuration.GetConnectionString("DefaultConnection");

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    option.UseSqlServer(connectionString);
});

//builder.Services.AddAuthorization(Options =>
//{
//    Options.AddPolicy("Reports.read", policy => policy.RequireClaim("scope", "reports.read"));
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
