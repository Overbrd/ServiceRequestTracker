using Microsoft.EntityFrameworkCore;
using ServiceRequestTracker.Models;

namespace ServiceRequestTracker.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }

  public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
}
