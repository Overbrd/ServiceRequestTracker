using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ServiceRequestTracker.Data;
using ServiceRequestTracker.Models;

namespace ServiceRequestTracker.Pages;

public class IndexModel : PageModel
{
  private readonly AppDbContext _context;

  public IndexModel(AppDbContext context)
  {
    _context = context;
  }

  public IList<ServiceRequest> Requests { get; private set; }
      = new List<ServiceRequest>();

  [BindProperty]
  public ServiceRequest NewRequest { get; set; } = new();

  public async Task OnGetAsync()
  {
    Requests = await _context.ServiceRequests
        .OrderByDescending(request => request.CreatedAtUtc)
        .ToListAsync();
  }

  public async Task<IActionResult> OnPostAsync()
  {
    if (!ModelState.IsValid)
    {
      await OnGetAsync();
      return Page();
    }

    NewRequest.Status = "New";
    NewRequest.CreatedAtUtc = DateTime.UtcNow;

    _context.ServiceRequests.Add(NewRequest);
    await _context.SaveChangesAsync();

    return RedirectToPage();
  }
}

