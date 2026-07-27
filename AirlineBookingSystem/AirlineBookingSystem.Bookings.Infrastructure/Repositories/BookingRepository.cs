using AirlineBookingSystem.Bookings.Core.Entities;
using AirlineBookingSystem.Bookings.Core.Repositories;
using Dapper;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Data;
using System.Text.Json.Serialization;

namespace AirlineBookingSystem.Bookings.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly IDatabase _redisDataBase;
    private const string RedisKeyPrefix = "booking_";

    public BookingRepository(IConnectionMultiplexer redisConnection)
    {
        _redisDataBase = redisConnection.GetDatabase();
    }

    public async Task AddBookingAsync(Booking booking)
    {
       var data = JsonConvert.SerializeObject(booking);
        await _redisDataBase.StringSetAsync($"{RedisKeyPrefix}{booking.Id}", data);
    }

    public async Task<Booking> GetBookingByIdAsync(Guid id)
    {
        var data = await _redisDataBase.StringGetAsync($"{ RedisKeyPrefix}{id}");
        return string.IsNullOrEmpty(data) ? null : JsonConvert.DeserializeObject<Booking>(data);
    }
}
