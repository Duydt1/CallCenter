using Microsoft.EntityFrameworkCore;
using OmiZns;
using OmiZns.Repositories;
using OmiZns.Services;
using Serilog;
using Serilog.Events; // Ensure this namespace is included

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDBContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient();

// Register services
builder.Services.AddScoped<IZnsService, ZnsService>();
builder.Services.AddScoped<IZaloOaService, ZaloOaService>();

// Register repositories
builder.Services.AddScoped<ITicketRepository, TicketRepository>();

// Setup Serilog
var logConfig = builder.Configuration.GetSection("LogSettings");
var infoPath = logConfig["InfoLogPath"];
var warningPath = logConfig["WarningLogPath"];
var errorPath = logConfig["ErrorLogPath"];
var outputTemplate = logConfig["OutputTemplate"];
Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Debug()
	.WriteTo.Console()
	.WriteTo.File(infoPath,
		restrictedToMinimumLevel: LogEventLevel.Information,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.WriteTo.File(warningPath,
		restrictedToMinimumLevel: LogEventLevel.Warning,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.WriteTo.File(errorPath,
		restrictedToMinimumLevel: LogEventLevel.Error,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.Enrich.FromLogContext()
	.CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers().AddJsonOptions(options =>
{
	options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll",
		builder =>
		{
			builder
				.AllowAnyOrigin()
				.AllowAnyHeader()
				.AllowAnyMethod();
		});
});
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
