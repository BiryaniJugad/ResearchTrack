using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.ResearchGroupPages;

public class DeleteModel : PageModel
{
    private readonly ResearchTrackContext _context;

    public DeleteModel(ResearchTrackContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ResearchGroup ResearchGroup { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var researchgroup = await _context.ResearchGroup.FirstOrDefaultAsync(m => m.Id == id);
        if (researchgroup is null)
        {
            return NotFound();
        }
        else
        {
            ResearchGroup = researchgroup;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var researchgroup = await _context.ResearchGroup.FindAsync(id);
        if (researchgroup != null)
        {
            ResearchGroup = researchgroup;
            _context.ResearchGroup.Remove(ResearchGroup);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
