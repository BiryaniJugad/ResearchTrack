using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.ResearchGroupPages;

public class EditModel : PageModel
{
    private readonly ResearchTrackContext _context;

    public EditModel(ResearchTrackContext context)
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
        ResearchGroup = researchgroup;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(ResearchGroup).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ResearchGroupExists(ResearchGroup.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool ResearchGroupExists(int id)
    {
        return _context.ResearchGroup.Any(e => e.Id == id);
    }
}
