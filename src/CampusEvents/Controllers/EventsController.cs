using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Services;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
    private readonly ILogger<EventsController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly TimeProvider _timeProvider;
    private readonly UserManager<ApplicationUser> _userManager;
    private const int DefaultPageSize = 10;

    private static readonly int[] AllowedPageSizes = { 10, 25, 50 };

    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public EventsController(
        ILogger<EventsController> logger,
        ApplicationDbContext context,
        TimeProvider timeProvider,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _timeProvider = timeProvider;
        _userManager = userManager;
    }

    // Retains the anonymous catalog-controller test seam; authenticated workflows use the full DI constructor.
    public EventsController(ILogger<EventsController> logger, ApplicationDbContext context, TimeProvider timeProvider)
    {
        _logger = logger;
        _context = context;
        _timeProvider = timeProvider;
        _userManager = null!;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, int? page, int? pageSize)
    {
        _logger.LogInformation("Loading Published upcoming CEMS events with public filters and paging.");

        var pageSizeWasSupplied = Request.Query.ContainsKey(nameof(pageSize));

        if (pageSizeWasSupplied && (!pageSize.HasValue || !AllowedPageSizes.Contains(pageSize.Value)))
        {
            var errorViewModel = new ErrorPageViewModel
            {
                Title = "Invalid Page Size", Message = "Choose a page size of 10, 25, or 50.",
                ReturnUrl = Url.Action("Index", "Events"), ReturnLabel = "Return to Events"
            };

            Response.StatusCode = StatusCodes.Status400BadRequest;

            return View("BadRequest", errorViewModel);
        }

        var currentPageSize = pageSize.GetValueOrDefault(DefaultPageSize);
        var now = _timeProvider.GetLocalNow().DateTime;

        IQueryable<Event> query = _context.Events
            .AsNoTracking()
            .Include(eventItem => eventItem.Category)
            .Where(eventItem => eventItem.Status == EventStatus.Published && eventItem.StartDateTime > now);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim(); // Match normalized text; retain the original value for the form.

            query = query.Where(eventItem => eventItem.Title.Contains(searchTerm) || eventItem.Location.Contains(searchTerm));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(eventItem => eventItem.CategoryId == categoryId.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)currentPageSize);

        var currentPage = page.GetValueOrDefault(1);

        if (currentPage < 1)
        {
            currentPage = 1;
        }

        if (totalPages > 0 && currentPage > totalPages)
        {
            currentPage = totalPages;
        }

        if (totalPages == 0)
        {
            currentPage = 1;
        }

        // EF Core Skip accepts an Int32 offset; calculate in a wider type before converting.
        var offset = ((long)currentPage - 1) * currentPageSize;

        if (offset > int.MaxValue)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return View("BadRequest", new ErrorPageViewModel
            {
                Title = "Page Range Unavailable",
                Message = "Choose an earlier page in the event catalog.", ReturnUrl = Url.Action("Index", "Events"),
                ReturnLabel = "Return to Events"
            });
        }

        var events = await query
            .OrderBy(eventItem => eventItem.StartDateTime)
            .ThenBy(eventItem => eventItem.Id)
            .Skip((int)offset)
            .Take(currentPageSize)
            .ToListAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync();

        var viewModel = new EventSearchViewModel
        {
            Events = events, Categories = categories, Search = search, CategoryId = categoryId,
            CurrentPage = currentPage, PageSize = currentPageSize, PageSizeOptions = AllowedPageSizes, TotalCount = totalCount,
            TotalPages = totalPages
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var eventItem = await _context.Events.AsNoTracking().Include(item => item.Category).Include(item => item.Organizer)
            .FirstOrDefaultAsync(item => item.Id == id && (item.Status == EventStatus.Published || item.Status == EventStatus.Cancelled));
        if (eventItem is null) return EventNotFound();
        var count = await _context.Registrations.CountAsync(r => r.EventId == eventItem.Id);
        var isRegistered = false;
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is not null) isRegistered = await _context.Registrations.AnyAsync(r => r.EventId == id && r.UserId == user.Id);
        }
        return View(new EventDetailsViewModel { EventItem = eventItem, CurrentRegistrationCount = count,
            RemainingCapacity = Math.Max(0, eventItem.Capacity - count), IsCurrentUserRegistered = isRegistered });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Manage()
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();

        var events = await _context.Events
            .AsNoTracking()
            .Include(item => item.Category)
            .Where(item => item.OrganizerId == organizer.Id)
            .OrderBy(item => item.StartDateTime)
            .ThenBy(item => item.Id)
            .ToListAsync();

        return View(events);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Registrations(int id)
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();
        var hasAdministratorAccess = User.IsInRole(RoleNames.Administrator);
        var eventInfo = await _context.Events.AsNoTracking().Where(item => item.Id == id &&
            (item.OrganizerId == organizer.Id || hasAdministratorAccess))
            .Select(item => new { item.Id, item.Title, item.Capacity }).SingleOrDefaultAsync();
        if (eventInfo is null) return EventNotFound();
        var participants = await _context.Registrations.AsNoTracking().Where(r => r.EventId == eventInfo.Id)
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
            .Select(r => new OrganizerRegistrationParticipantViewModel { DisplayName = r.User.DisplayName,
                Email = r.User.Email ?? string.Empty, RegisteredAt = r.CreatedAt }).ToListAsync();
        var count = participants.Count;
        return View(new OrganizerRegistrationViewModel { EventId = eventInfo.Id, EventTitle = eventInfo.Title,
            Capacity = eventInfo.Capacity, CurrentRegistrationCount = count, RemainingCapacity = Math.Max(0, eventInfo.Capacity-count), Participants = participants });
    }

    private async Task PopulateCategoryOptionsAsync(EventInputModel model)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync();

        model.CategoryOptions = categories
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToList();
    }

    private async Task ValidateCategoryAsync(EventInputModel model)
    {
        if (!model.CategoryId.HasValue || model.CategoryId.Value <= 0) return;

        var exists = await _context.Categories
            .AnyAsync(category => category.Id == model.CategoryId.Value);

        if (!exists)
            ModelState.AddModelError(nameof(model.CategoryId), "Select an existing Category.");
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Create()
    {
        var model = new EventInputModel();
        await PopulateCategoryOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventInputModel model)
    {
        await ValidateCategoryAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateCategoryOptionsAsync(model);
            return View(model);
        }

        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();

        var now = _timeProvider.GetLocalNow().DateTime;
        var eventItem = new Event
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            CategoryId = model.CategoryId!.Value,
            Location = model.Location.Trim(),
            StartDateTime = model.StartDateTime!.Value,
            EndDateTime = model.EndDateTime!.Value,
            Capacity = model.Capacity!.Value,
            OrganizerId = organizer.Id,
            Status = EventStatus.Draft,
            CreatedAt = now
        };

        _context.Events.Add(eventItem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Manage));
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Edit(int id)
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();

        var eventItem = await _context.Events.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.OrganizerId == organizer.Id);

        if (eventItem is null) return EventNotFound();

        if (!IsEditable(eventItem))
            return EventNotFound();

        var model = new EventInputModel
        {
            Title = eventItem.Title,
            Description = eventItem.Description,
            CategoryId = eventItem.CategoryId,
            Location = eventItem.Location,
            StartDateTime = eventItem.StartDateTime,
            EndDateTime = eventItem.EndDateTime,
            Capacity = eventItem.Capacity
        };

        await PopulateCategoryOptionsAsync(model);
        ViewData["EventId"] = id;
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventInputModel model)
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var eventItem = await LoadOwnedEventForUpdateAsync(id, organizer.Id);
        if (eventItem is null) { await transaction.RollbackAsync(); return EventNotFound(); }
        if (!IsEditable(eventItem))
        {
            await transaction.RollbackAsync();
            return EventNotFound();
        }
        await ValidateCategoryAsync(model);
        if (eventItem.Status == EventStatus.Published)
        {
            // BR-EVT-009: capacity may not drop below current registrations (row is locked by LoadOwnedEventForUpdateAsync).
            if (model.Capacity is int proposedCapacity)
            {
                var count = await _context.Registrations.CountAsync(r => r.EventId == eventItem.Id);
                if (proposedCapacity < count) ModelState.AddModelError(nameof(EventInputModel.Capacity),
                    $"Capacity cannot be lower than the current registration count ({count}).");
            }
            // A Published Event must remain upcoming.
            if (model.StartDateTime is DateTime proposedStart && proposedStart <= _timeProvider.GetLocalNow().DateTime)
                ModelState.AddModelError(nameof(EventInputModel.StartDateTime),
                    "A Published Event must start in the future.");
        }
        if (!ModelState.IsValid)
        { await transaction.RollbackAsync(); await PopulateCategoryOptionsAsync(model); ViewData["EventId"] = id; return View(model); }
        eventItem.Title=model.Title.Trim(); eventItem.Description=model.Description.Trim(); eventItem.CategoryId=model.CategoryId!.Value;
        eventItem.Location=model.Location.Trim(); eventItem.StartDateTime=model.StartDateTime!.Value; eventItem.EndDateTime=model.EndDateTime!.Value;
        eventItem.Capacity=model.Capacity!.Value;
        await _context.SaveChangesAsync(); await transaction.CommitAsync();
        TempData["StatusMessage"]=$"{eventItem.Title} was updated."; return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int id)
    {
        var organizer = await _userManager.GetUserAsync(User); if (organizer is null) return Challenge();
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var item = await EventWriteLock.LoadAsync(_context, id);
        if (item is null || item.OrganizerId != organizer.Id) { await transaction.RollbackAsync(); return EventNotFound(); }
        if (item.Status != EventStatus.Draft) { await transaction.RollbackAsync(); TempData["ErrorMessage"]="Only a Draft Event can be published."; return RedirectToAction(nameof(Manage)); }
        if (item.StartDateTime <= _timeProvider.GetLocalNow().DateTime) { await transaction.RollbackAsync(); TempData["ErrorMessage"]="A Draft Event can be published only before its start date and time."; return RedirectToAction(nameof(Manage)); }
        item.Status=EventStatus.Published; await _context.SaveChangesAsync(); await transaction.CommitAsync();
        TempData["StatusMessage"]=$"{item.Title} was published."; return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var organizer = await _userManager.GetUserAsync(User); if (organizer is null) return Challenge();
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var item = await EventWriteLock.LoadAsync(_context, id);
        if (item is null || item.OrganizerId != organizer.Id) { await transaction.RollbackAsync(); return EventNotFound(); }
        if (item.Status != EventStatus.Published) { await transaction.RollbackAsync(); TempData["ErrorMessage"]="Only a Published Event can be cancelled."; return RedirectToAction(nameof(Manage)); }
        if (item.StartDateTime <= _timeProvider.GetLocalNow().DateTime) { await transaction.RollbackAsync(); TempData["ErrorMessage"]="A Published Event can be cancelled only before it starts."; return RedirectToAction(nameof(Manage)); }
        item.Status=EventStatus.Cancelled; await _context.SaveChangesAsync(); await transaction.CommitAsync();
        TempData["StatusMessage"]=$"{item.Title} was cancelled."; return RedirectToAction(nameof(Manage));
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Delete(int id)
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer is null) return Challenge();

        var eventItem = await _context.Events
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id &&
                item.OrganizerId == organizer.Id && item.Status == EventStatus.Draft);

        if (eventItem is null) return EventNotFound();
        return View(eventItem);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var organizer = await _userManager.GetUserAsync(User); if (organizer is null) return Challenge();
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var item = await LoadOwnedEventForUpdateAsync(id, organizer.Id);
        if (item is null) { await transaction.RollbackAsync(); return EventNotFound(); }
        if (item.Status != EventStatus.Draft) { await transaction.RollbackAsync(); TempData["ErrorMessage"]="Only a Draft Event can be permanently deleted."; return RedirectToAction(nameof(Manage)); }
        if (await _context.Registrations.AnyAsync(r => r.EventId == item.Id))
        { await transaction.RollbackAsync(); TempData["ErrorMessage"]="This Draft Event cannot be deleted while current Registrations exist."; return RedirectToAction(nameof(Manage)); }
        _context.Events.Remove(item); await _context.SaveChangesAsync(); await transaction.CommitAsync();
        TempData["StatusMessage"]=$"{item.Title} was permanently deleted."; return RedirectToAction(nameof(Manage));
    }

    private async Task<Event?> LoadOwnedEventForUpdateAsync(int id, string organizerId)
    {
        var item = await EventWriteLock.LoadAsync(_context, id);
        return item?.OrganizerId == organizerId ? item : null;
    }

    // Draft Events, and Published Events that have not started, may be edited. Cancelled or started Events may not (BR-EVT-010).
    private bool IsEditable(Event item) =>
        item.Status == EventStatus.Draft ||
        (item.Status == EventStatus.Published && item.StartDateTime > _timeProvider.GetLocalNow().DateTime);

    private ViewResult EventNotFound()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("EventNotFound");
    }
}
