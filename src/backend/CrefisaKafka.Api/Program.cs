using CrefisaKafka.Application;
using CrefisaKafka.Application.Common.Exceptions;
using CrefisaKafka.Infrastructure;
using CrefisaKafka.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddKafkaOutboxPublisher();

var app = builder.Build();

await app.Services.EnsureDatabaseCreatedAsync(app.Logger);

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = feature?.Error;
        var (statusCode, title) = exception switch
        {
            AppValidationException => (StatusCodes.Status400BadRequest, "Requisicao invalida"),
            AppConflictException => (StatusCodes.Status409Conflict, "Conflito de idempotencia"),
            _ => (StatusCodes.Status500InternalServerError, "Erro inesperado")
        };

        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception?.Message,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problem);
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Angular");

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    name = "Crefisa Kafka Didatico",
    message = "Use /swagger ou POST /api/loan-requests."
}));

await app.RunAsync();
