using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ResearchTrack.Models;

public enum GroupStatus
{
    [Display(Name = "PENDING")] Pending,
    [Display(Name = "APPROVED")] Approved,
    [Display(Name = "FOR REVISION")] ForRevision,
    [Display(Name = "UPDATED DISCLOSURE STATEMENT")] UpdatedDisclosureStatement,
    [Display(Name = "FOR PICK-UP")] ForPickUp,
    [Display(Name = "FOR UPLOAD REPOSITORY")] ForUploadRepository,
    [Display(Name = "DONE")] Done
}

// A row on the Masterfile. A group appears here only once it is submitted (registered),
// so its members are final and are not edited by any user afterwards.
[Index(nameof(TrackingNo), IsUnique = true)]
public class ResearchGroup
{
    public int Id { get; set; }

    // ---------- Added by STAFF ----------
    [Required, StringLength(6)]
    [Display(Name = "Tracking No.")]
    public string TrackingNo { get; set; } = "";            // e.g. 000601

    public GroupStatus Status { get; set; } = GroupStatus.Pending;

    [Range(0, 100)]
    [Display(Name = "AI Score (%)")]
    public int? AiScore { get; set; }

    [Range(0, 100)]
    [Display(Name = "Similarity (%)")]
    public int? Similarity { get; set; }

    [StringLength(1000)]
    public string? Remarks { get; set; }

    // ---------- Submitted by STUDENTS (registration form) ----------
    [Required, StringLength(300)]
    [Display(Name = "Manuscript Title")]
    public string Title { get; set; } = "";

    [Required, StringLength(10)]                            // BSCS, BSIT, BSHM, BSTM (was 2 characters)
    [Display(Name = "Course Code")]
    public string CourseCode { get; set; } = "";

    [Required, StringLength(50)]
    public string Section { get; set; } = "";               // e.g. BSCS - CS701

    [Required, StringLength(120)]
    public string Adviser { get; set; } = "";

    [StringLength(40)]
    [Display(Name = "Semester Year")]
    public string? SemesterYear { get; set; }               // e.g. First Semester 2025-2026

    // Study load upload. The file itself is saved on disk (App_Data/StudyLoads), not in the database.
    [StringLength(200)]
    [Display(Name = "Study Load")]
    public string? StudyLoadFileName { get; set; }          // original file name, for display

    [StringLength(100)]
    public string? StudyLoadStoredName { get; set; }        // random file name on disk

    // The login account of the group leader (ApplicationUser.Id). The leader's email lives on that account.
    [StringLength(450)]
    public string? LeaderUserId { get; set; }

    // Leader + members. The form starts with 3 slots and lets the leader add or remove
    // slots before submitting. Once saved, the list is not changed.
    public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();

    // ---------- Not stored ----------
    public const int DefaultMemberCount = 3;

    [NotMapped] public GroupMember? Leader => Members.FirstOrDefault(m => m.IsLeader);

    // For the submission form: the leader plus empty slots, up to the preset 3.
    public static ResearchGroup CreateWithDefaultSlots()
    {
        var g = new ResearchGroup();
        g.Members.Add(new GroupMember { IsLeader = true });
        for (int i = 1; i < DefaultMemberCount; i++) g.Members.Add(new GroupMember());
        return g;
    }
}

public class GroupMember
{
    public int Id { get; set; }

    public int ResearchGroupId { get; set; }
    public ResearchGroup? ResearchGroup { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    public bool IsLeader { get; set; }
}