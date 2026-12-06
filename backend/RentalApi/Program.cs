using RentalApi.Repositories;
using RentalApi.Data;
using RentalApi.Policies;
using RentalApi.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
builder.Services.AddHostedService<ReminderWorker>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
