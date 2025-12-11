using Microsoft.EntityFrameworkCore;
using SchoolAttendanceManagement.Data;
using SchoolAttendanceManagement.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AttendanceDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("myconn")));
// Add services to the container.

builder.Services.AddTransient<IAttendanceService, AttendanceService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
