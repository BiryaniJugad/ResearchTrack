using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.ResearchGroupPages
{
    public class IndexModel : PageModel
    {
        private readonly ResearchTrackContext _context;

        public IndexModel(ResearchTrackContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [TempData]
        public string? Message { get; set; }

        public IList<ResearchGroup> Groups { get; set; } = new List<ResearchGroup>();
        public int TotalGroups { get; set; }
        public int TotalStudents { get; set; }

        public async Task OnGetAsync()
        {
            TotalGroups = await _context.ResearchGroup.CountAsync();
            TotalStudents = await _context.ResearchGroup.SelectMany(g => g.Members).CountAsync();

            var query = _context.ResearchGroup.Include(g => g.Members).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                var s = Search.Trim();
                query = query.Where(g =>
                    g.TrackingNo.Contains(s) ||
                    g.Title.Contains(s) ||
                    g.Section.Contains(s) ||
                    g.Adviser.Contains(s) ||
                    g.Members.Any(m => m.Name.Contains(s)));
            }

            Groups = await query.OrderBy(g => g.TrackingNo).ToListAsync();
        }
    }

    // Small helper used by both Index and Details for the status text and badge color.
    public static class StatusUi
    {
        public static string Label(GroupStatus s) =>
            s.GetType().GetField(s.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? s.ToString();

        public static string Css(GroupStatus s) => s switch
        {
            GroupStatus.Approved => "st-green",
            GroupStatus.ForPickUp => "st-teal",
            GroupStatus.ForUploadRepository => "st-blue",
            GroupStatus.Done => "st-green-dark",
            GroupStatus.Pending => "st-amber",
            GroupStatus.ForRevision => "st-red",
            GroupStatus.UpdatedDisclosureStatement => "st-gold",
            _ => "st-gray"
        };
    }
}