using CampusCourse.Data;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Data.Repositories;
using CampusCourse.Middleware;
using CampusCourse.Security.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CampusCourse.Services;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Domain.Services;
using CampusCourse.Security;

var builder = WebApplication.CreateBuilder(args);

//#### Add services to the container.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddScoped<ICourseService, CourseService>();


builder.Services.AddScoped<ITokenService, TokenService>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UserContextHelper>();
//#

//#### JWT
var tokenConfigurations = new TokenConfigurations();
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
        ValidIssuer = TokenConfigurations.Issuer,
        ValidateAudience = true,
        ValidAudience = TokenConfigurations.Audience,
        ValidateLifetime = true,
        IssuerSigningKey = TokenConfigurations.GetSymmetricSecurityKey(),
        ValidateIssuerSigningKey = true,
    };
});
//#

//#### Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});

//#

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

//#### Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//#

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
