using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RentalApi.Repositories;
using RentalApi.Data;
using RentalApi.Policies;
using RentalApi.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste only the token here (login first)."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] { }
        }
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<JwtService>();

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<RentalRepository>();
builder.Services.AddScoped<IDiscountPolicy, LongRentalDiscount>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<IFinePolicy, LateReturnFine>();
builder.Services.AddScoped<IFinePolicy, DamageFine>();
builder.Services.AddScoped<ICommissionPolicy, PercentageCommission>();
builder.Services.AddScoped<ReturnService>();
builder.Services.AddScoped<ReportRepository>();
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<INotificationSender, EmailSender>();
builder.Services.AddScoped<INotificationSender, SmsSender>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<VehicleAdminRepository>();
builder.Services.AddScoped<CancellationFine>();
builder.Services.AddScoped<CancellationRepository>();
builder.Services.AddScoped<CancellationService>();
builder.Services.AddScoped<ReminderRepository>();
builder.Services.AddScoped<MyRentalsRepository>();
builder.Services.AddHostedService<ReminderWorker>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
