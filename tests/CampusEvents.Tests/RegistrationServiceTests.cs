using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class RegistrationServiceTests
{
    private static FakeTimeProvider FixedClock()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
        clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone("CEMS-UTC-04", TimeSpan.FromHours(-4), "CEMS UTC-04", "CEMS UTC-04"));
        return clock;
    }

    private static async Task<(int EventId, string UserA, string UserB)> SeedAsync(IsolatedSqlServerDatabase database, EventStatus status, int capacity, FakeTimeProvider clock)
    {
        await using var db = database.CreateContext();
        var organizer = new ApplicationUser { Id = Guid.NewGuid().ToString("N"), UserName = "organizer@test.local", Email = "organizer@test.local", DisplayName = "Organizer" };
        var a = new ApplicationUser { Id = Guid.NewGuid().ToString("N"), UserName = "a@test.local", Email = "a@test.local", DisplayName = "A" };
        var b = new ApplicationUser { Id = Guid.NewGuid().ToString("N"), UserName = "b@test.local", Email = "b@test.local", DisplayName = "B" };
        db.Users.AddRange(organizer, a, b);
        var category = new Category { Name = "Registration Tests" }; db.Categories.Add(category); await db.SaveChangesAsync();
        var start = clock.GetLocalNow().DateTime.AddDays(1);
        var item = new Event { Title = "Capacity Test", Description = "Registration test", Location = "Room", CategoryId = category.Id,
            OrganizerId = organizer.Id, Status = status, StartDateTime = start, EndDateTime = start.AddHours(2), Capacity = capacity, CreatedAt = clock.GetLocalNow().DateTime };
        db.Events.Add(item); await db.SaveChangesAsync(); return (item.Id, a.Id, b.Id);
    }

    [Fact]
    public async Task DraftEvent_IsUnavailable()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync(); var clock = FixedClock();
        var (eventId, userId, _) = await SeedAsync(database, EventStatus.Draft, 2, clock);
        await using var db = database.CreateContext();
        Assert.Equal(RegistrationAttemptStatus.Unavailable, await new RegistrationService(db, clock).TryRegisterAsync(userId, eventId));
        Assert.Equal(0, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task SameUser_CannotRegisterTwice()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync(); var clock = FixedClock();
        var (eventId, userId, _) = await SeedAsync(database, EventStatus.Published, 2, clock);
        await using (var first = database.CreateContext()) Assert.Equal(RegistrationAttemptStatus.Success, await new RegistrationService(first, clock).TryRegisterAsync(userId, eventId));
        await using (var second = database.CreateContext()) Assert.Equal(RegistrationAttemptStatus.Duplicate, await new RegistrationService(second, clock).TryRegisterAsync(userId, eventId));
        await using var check = database.CreateContext(); Assert.Equal(1, await check.Registrations.CountAsync(r => r.UserId == userId && r.EventId == eventId));
    }

    [Fact]
    public async Task CompetingRequests_ForLastSeat_OnlyOnePersists()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync(); var clock = FixedClock();
        var (eventId, userA, userB) = await SeedAsync(database, EventStatus.Published, 1, clock);
        async Task<RegistrationAttemptStatus> Attempt(string userId)
        { await using var db = database.CreateContext(); return await new RegistrationService(db, clock).TryRegisterAsync(userId, eventId); }
        var results = await Task.WhenAll(Attempt(userA), Attempt(userB));
        Assert.Single(results.Where(x => x == RegistrationAttemptStatus.Success));
        Assert.Single(results.Where(x => x == RegistrationAttemptStatus.Full));
        await using var check = database.CreateContext();
        Assert.Equal(1, await check.Registrations.CountAsync(r => r.EventId == eventId));
        Assert.True(await check.Registrations.CountAsync(r => r.EventId == eventId) <= await check.Events.Where(e => e.Id == eventId).Select(e => e.Capacity).SingleAsync());
    }
}
