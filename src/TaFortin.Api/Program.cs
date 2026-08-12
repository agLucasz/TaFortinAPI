using TaFortin.Api.Extensions;
using TaFortin.Application;
using TaFortin.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandling();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
