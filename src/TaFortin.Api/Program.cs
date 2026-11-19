using TaFortin.Api.Extensions;
using TaFortin.Application;
using TaFortin.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddControllers();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("DevCors", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
}

var app = builder.Build();

app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
    // CORS antes de qualquer redirect: o preflight (OPTIONS) não pode receber 307.
    // Em dev o front (web e emulador Android em 10.0.2.2) consome a API via HTTP.
    app.UseCors("DevCors");
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
