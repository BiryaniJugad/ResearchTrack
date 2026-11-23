using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.ResearchGroupPages
{
    public class DetailsModel : PageModel
    {
        private readonly ResearchTrackContext _context;

        public DetailsModel(ResearchTrackContext context)
        {
            _context = context;
        }

        public ResearchGroup Group { get; set; } = default!;

        [BindProperty]
        public EvaluationInput Input { get; set; } = new();

        // Only the staff-encoded fields can be changed here. Members are read-only.
        public class EvaluationInput
        {
            public GroupStatus Status { get; set; }

            [Range(0, 100)]
            [Display(Name = "Similarity (%)")]
            public int? Similarity { get; set; }

            [Range(0, 100)]
            [Display(Name = "AI Score (%)")]
            public int? AiScore { get; set; }

            [StringLength(1000)]
            [Display(Name = "Evaluator Remarks")]
            public string? Remarks { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var group = await _context.ResearchGroup
                .Include(g => g.Members)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null) return NotFound();

            Group = group;
            Input = new EvaluationInput
            {
                Status = group.Status,
                Similarity = group.Similarity,
                AiScore = group.AiScore,
                Remarks = group.Remarks
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var group = await _context.ResearchGroup
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null) return NotFound();

            if (!ModelState.IsValid)
            {
                Group = group;   // redisplay the page with the validation messages
                return Page();
            }

            group.Status = Input.Status;
            group.Similarity = Input.Similarity;
            group.AiScore = Input.AiScore;
            group.Remarks = Input.Remarks?.Trim();

            await _context.SaveChangesAsync();

            TempData["Message"] = $"Saved changes to Tracking #{group.TrackingNo}.";
            return RedirectToPage("./Index");
        }
    }
}
