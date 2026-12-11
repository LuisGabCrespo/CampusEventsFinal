# Optional: temporary 52-Event pagination practice data (Development only)

Use ONLY in your own disposable Development database. Remove it after manual verification (cleanup below).

## Insert (temporarily add to Program.cs inside the Development scope, right after `await DbInitializer.SeedAsync(context, timeProvider);`)

Requires `using CampusEvents.Models;` at the top of Program.cs.

```csharp
var academicId = await context.Categories
    .Where(category => category.Name == "Academic")
    .Select(category => category.Id)
    .SingleAsync();

if (!await context.Events.AnyAsync(eventItem => eventItem.Title == "Pagination Practice Workshop 01"))
{
    var createdAt = timeProvider.GetLocalNow().DateTime;
    var practiceEvents = new List<Event>();

    for (var number = 1; number <= 52; number++)
    {
        var start = createdAt.Date.AddDays(20 + (number - 1) / 2).AddHours(14);

        practiceEvents.Add(new Event
        {
            Title = $"Pagination Practice Workshop {number:00}",
            Description = "A Development Event for testing paginated results.",
            Location = "Learning Commons", StartDateTime = start, EndDateTime = start.AddHours(2), Capacity = 30,
            Status = EventStatus.Published, CreatedAt = createdAt, CategoryId = academicId, OrganizerId = "seed-organizer-001"
        });
    }

    context.Events.AddRange(practiceEvents);
    await context.SaveChangesAsync();
}
```

With the two original public Events this gives 54 matches: size 10 → 6 pages (last has 4), size 25 → 3 pages, size 50 → 2 pages.

## Cleanup (run once, then remove the snippet)

```csharp
var practiceEventsToRemove = await context.Events
    .Where(eventItem => eventItem.Title.StartsWith("Pagination Practice Workshop ") &&
        eventItem.Description == "A Development Event for testing paginated results." &&
        eventItem.Location == "Learning Commons" && eventItem.OrganizerId == "seed-organizer-001")
    .ToListAsync();

if (practiceEventsToRemove.Count != 52)
{
    throw new InvalidOperationException("Expected exactly 52 practice Events; inspect Development data before cleanup.");
}

context.Events.RemoveRange(practiceEventsToRemove);
await context.SaveChangesAsync();
```
