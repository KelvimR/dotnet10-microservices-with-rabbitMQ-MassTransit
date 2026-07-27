using AirlineBookingSystem.Bookings.Application.Consumers;
using AirlineBookingSystem.Bookings.Application.Handlers;
using AirlineBookingSystem.Bookings.Core.Repositories;
using AirlineBookingSystem.Bookings.Infrastructure.Repositories;
using AirlineBookingSystem.BuildingBlocks.Common;
using MassTransit;
using Microsoft.AspNetCore.Hosting.Builder;
using Microsoft.Data.SqlClient;
using StackExchange.Redis;
using System.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

//MassTransit
builder.Services.AddMassTransit(config =>
{
    //Mark this as consumer
    config.AddConsumer<NotificationEventConsumer>();
    
    config.UsingRabbitMq((ct, cfg) =>
    {
        //cfg.Host(builder.Configuration["EventBusSettings:HostAddress"]);
        cfg.Host(builder.Configuration["EventBusSettings:Host"], "/", h =>
        {
            h.Username(builder.Configuration["EventBusSettings:Username"]);
            h.Password(builder.Configuration["EventBusSettings:Password"]);
        });

        cfg.ReceiveEndpoint(EventBusConstant.NotificationSentQueue, c =>
        {
            c.ConfigureConsumer<NotificationEventConsumer>(ct);
        });

    });
});

//Redis
var redisConfiguration = builder.Configuration["CacheSettings:ConnectionString"];
var redis = ConnectionMultiplexer.Connect(redisConfiguration);
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);

//Register MediatR
var assemblies = new Assembly[]
{
    Assembly.GetExecutingAssembly(),
    typeof(CreateBookingHandler).Assembly,
    typeof(GetBookingHandler).Assembly
};
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
