using Microsoft.EntityFrameworkCore;

public class ResearchTrackContext(DbContextOptions<ResearchTrackContext> options) : DbContext(options)
{
    public DbSet<ResearchTrack.Models.ResearchGroup> ResearchGroup { get; set; } = default!;

}
