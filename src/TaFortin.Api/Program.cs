using MediatR;
using TaFortin.Api.Extensions;
using TaFortin.Application;
using TaFortin.Application.Exercises.Commands.SyncExercisesFromWger;
using TaFortin.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandling();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapPost("/test/wger-sync", async (IMediator mediator, CancellationToken ct) =>
{
    var synced = await mediator.Send(new SyncExercisesFromWgerCommand(), ct);
    return Results.Ok(new { synced });
});

app.Run();
