using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

public class ResearchTrackContext(DbContextOptions<ResearchTrackContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ResearchTrack.Models.ResearchGroup> ResearchGroup { get; set; } = default!;
    public DbSet<ResearchTrack.Models.GroupMember> GroupMembers { get; set; } = default!;
}