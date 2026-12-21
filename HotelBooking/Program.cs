using HotelBooking.Application.Abstractions;
using HotelBooking.Application.Exceptions;
using HotelBooking.Application.Services;
using HotelBooking.Domain.Exceptions;
using HotelBooking.Infrastructure.Repositories;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// The in-memory repository holds the data, so it must live as long as the app.
builder.Services.AddSingleton<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomService, RoomService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (statusCode, message) = error switch
        {
            RoomNotFoundException => (StatusCodes.Status404NotFound, error.Message),
            BookingConflictException => (StatusCodes.Status409Conflict, error.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, error.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new { error = message });
    });
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Lets the integration tests start the API with WebApplicationFactory<Program>.
public partial class Program { }
