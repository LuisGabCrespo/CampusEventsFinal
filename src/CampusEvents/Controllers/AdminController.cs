using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Services;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CampusEvents.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class AdminController : Controller
{
    private const int DefaultPageSize=10;
    private static readonly int[] AllowedPageSizes={10,25,50};
    private readonly ApplicationDbContext _context; private readonly TimeProvider _timeProvider;
    public AdminController(ApplicationDbContext context, TimeProvider timeProvider){_context=context;_timeProvider=timeProvider;}
    [HttpGet] public IActionResult Index()=>View();
    [HttpGet] public async Task<IActionResult> Events(int? page,int? pageSize)
    {
        if(Request.Query.ContainsKey(nameof(pageSize))&&(!pageSize.HasValue||!AllowedPageSizes.Contains(pageSize.Value)))
        {Response.StatusCode=400;return View("BadRequest",new ErrorPageViewModel{Title="Invalid Page Size",Message="Choose a page size of 10, 25, or 50.",ReturnUrl=Url.Action(nameof(Events),"Admin"),ReturnLabel="Return to Administrator Event Oversight"});}
        var size=pageSize.GetValueOrDefault(DefaultPageSize); var query=_context.Events.AsNoTracking(); var count=await query.CountAsync();
        var pages=(int)Math.Ceiling(count/(double)size); var current=Math.Max(1,page.GetValueOrDefault(1)); if(pages==0)current=1;else if(current>pages)current=pages;
        var offset=((long)current-1)*size;if(offset>int.MaxValue){Response.StatusCode=400;return View("BadRequest",new ErrorPageViewModel{Title="Page Range Unavailable",Message="Choose an earlier page in Administrator Event Oversight.",ReturnUrl=Url.Action(nameof(Events),"Admin"),ReturnLabel="Return to Administrator Event Oversight"});}
        var rows=await query.Include(e=>e.Category).Include(e=>e.Organizer).OrderBy(e=>e.StartDateTime).ThenBy(e=>e.Id).Skip((int)offset).Take(size).ToListAsync();
        return View(new AdminEventsViewModel{Events=rows,TotalCount=count,CurrentPage=current,PageSize=size,TotalPages=pages,PageSizeOptions=AllowedPageSizes});
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> CancelEvent(int id,int? page,int? pageSize)
    {
        var p=Math.Max(1,page.GetValueOrDefault(1));var size=pageSize.HasValue&&AllowedPageSizes.Contains(pageSize.Value)?pageSize.Value:DefaultPageSize;var route=new{page=p,pageSize=size};
        await using var tx=await _context.Database.BeginTransactionAsync();var item=await EventWriteLock.LoadAsync(_context,id);
        if(item is null){await tx.RollbackAsync();return NotFound();}
        if(item.Status!=EventStatus.Published){await tx.RollbackAsync();TempData["ErrorMessage"]="Only a Published Event can be cancelled.";return RedirectToAction(nameof(Events),route);}
        if(item.StartDateTime<=_timeProvider.GetLocalNow().DateTime){await tx.RollbackAsync();TempData["ErrorMessage"]="A Published Event can be cancelled only before it starts.";return RedirectToAction(nameof(Events),route);}
        item.Status=EventStatus.Cancelled;await _context.SaveChangesAsync();await tx.CommitAsync();TempData["StatusMessage"]=$"{item.Title} was cancelled by an Administrator.";return RedirectToAction(nameof(Events),route);
    }
}
