using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;
using System.ComponentModel.DataAnnotations;

namespace ResearchTrack.Pages.ResearchGroupPages;

public class CreateModel : PageModel
{
    private readonly ResearchTrackContext _context;

    public CreateModel(ResearchTrackContext context)
    {
        _context = context;
    } 
    [BindProperty]
    public CreateInput Input { get; set; } = new();

    public string NextTrackingNo { get; set; } = "";
    public List<SelectListItem> CourseCodes { get; set; } = new();

    // Only the fields students/staff enter when creating a group.
    // Status starts as Pending; AI Score, Similarity and Remarks are encoded later from Inspect.
    public class CreateInput
    {
        [Required, StringLength(300)]
        [Display(Name = "Manuscript Title")]
        public string Title { get; set; } = "";

        [Required]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; } = "";

        [Required, StringLength(50)]
        public string Section { get; set; } = "";

        [Required, StringLength(120)]
        public string Adviser { get; set; } = "";

        [Required(ErrorMessage = "Enter the group leader's name.")]
        [StringLength(120)]
        [Display(Name = "Group Leader")]
        public string LeaderName { get; set; } = "";

        public List<string> MemberNames { get; set; } = new();
    }

    private static readonly (string Code, string Label)[] Courses =
    {
            ("A1", "A1 - BSHM / BSTM"),
            ("B1", "B1 - BEED / BSED / BSEE"),
            ("C1", "C1 - BSIT"),
            ("C2", "C2 - BSCS / BSCPE"),
            ("D1", "D1 - BSN"),
        };

    public async Task OnGetAsync()
    {
        await PrepareAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Drop empty member rows
        var names = (Input.MemberNames ?? new List<string>())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim())
            .ToList();
        Input.MemberNames = names;

        if (names.Any(n => n.Length > 120))
            ModelState.AddModelError("Input.MemberNames", "Member names must be 120 characters or fewer.");

        if (!string.IsNullOrEmpty(Input.CourseCode) && !Courses.Any(c => c.Code == Input.CourseCode))
            ModelState.AddModelError("Input.CourseCode", "Select a valid course code.");

        if (!ModelState.IsValid)
        {
            await PrepareAsync();
            return Page();
        }

        var group = new ResearchGroup
        {
            TrackingNo = await BuildNextTrackingNoAsync(),
            Title = Input.Title.Trim(),
            CourseCode = Input.CourseCode,
            Section = Input.Section.Trim(),
            Adviser = Input.Adviser.Trim(),
            Status = GroupStatus.Pending
        };

        group.Members.Add(new GroupMember { Name = Input.LeaderName.Trim(), IsLeader = true });
        foreach (var n in names)
            group.Members.Add(new GroupMember { Name = n });

        _context.Add(group);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Added Tracking #{group.TrackingNo} to the Research Masterfile.";
        return RedirectToPage("./Index");
    }

    private async Task PrepareAsync()
    {
        NextTrackingNo = await BuildNextTrackingNoAsync();
        CourseCodes = Courses.Select(c => new SelectListItem(c.Label, c.Code)).ToList();

        // Preset: the leader plus 2 member rows (3 people in total)
        Input.MemberNames ??= new List<string>();
        while (Input.MemberNames.Count < 2) Input.MemberNames.Add("");
    }

    private async Task<string> BuildNextTrackingNoAsync()
    {
        var last = await _context.Set<ResearchGroup>()
            .OrderByDescending(g => g.TrackingNo)
            .Select(g => g.TrackingNo)
            .FirstOrDefaultAsync();

        var number = int.TryParse(last, out var v) ? v : 0;
        return (number + 1).ToString("D6");
    }
}
