using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly ResearchTrackContext _db;                 // resolves to YOUR context (see the line in Program.cs)
        private readonly IWebHostEnvironment _env;

        public RegisterModel(
            UserManager<ApplicationUser> users,
            SignInManager<ApplicationUser> signIn,
            ResearchTrackContext db,
            IWebHostEnvironment env)
        {
            _users = users;
            _signIn = signIn;
            _db = db;
            _env = env;
        }

        [BindProperty]
        public RegisterInput Input { get; set; } = new();

        public List<SelectListItem> CourseCodes { get; set; } = new();
        public List<SelectListItem> SemesterYears { get; set; } = new();

        // Edit these lists when new programs or semesters are needed.
        private static readonly (string Code, string Label)[] Courses =
        {
            ("BSCS", "BSCS - Computer Science"),
            ("BSIT", "BSIT - Information Technology"),
            ("BSHM", "BSHM - Hospitality Management"),
            ("BSTM", "BSTM - Tourism Management"),
        };

        private static readonly string[] Semesters =
        {
            "First Semester 2025-2026",
            "Second Semester 2025-2026",
            "First Semester 2026-2027",
            "Second Semester 2026-2027",
        };

        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private const long MaxFileBytes = 5 * 1024 * 1024;   // 5 MB

        public class RegisterInput
        {
            [Required(ErrorMessage = "Enter the group leader's name.")]
            [StringLength(120)]
            [Display(Name = "Leader Name")]
            public string LeaderName { get; set; } = "";

            public List<string> MemberNames { get; set; } = new();

            [Required, EmailAddress, StringLength(256)]
            public string Email { get; set; } = "";

            [Required, StringLength(120)]
            public string Adviser { get; set; } = "";

            [Required, StringLength(300)]
            [Display(Name = "Research Title")]
            public string ResearchTitle { get; set; } = "";

            [Required]
            [Display(Name = "Course Code")]
            public string CourseCode { get; set; } = "";

            [Required, StringLength(50)]
            public string Section { get; set; } = "";

            [Required]
            [Display(Name = "Semester Year")]
            public string SemesterYear { get; set; } = "";

            [Required(ErrorMessage = "Upload your study load (PDF, JPG or PNG).")]
            [Display(Name = "Study Load")]
            public IFormFile? StudyLoad { get; set; }

            [Required, StringLength(100, MinimumLength = 8)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [DataType(DataType.Password)]
            [Display(Name = "Confirm Password")]
            [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
            public string ConfirmPassword { get; set; } = "";
        }

        public void OnGet()
        {
            Prepare();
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

            if (!string.IsNullOrEmpty(Input.SemesterYear) && !Semesters.Contains(Input.SemesterYear))
                ModelState.AddModelError("Input.SemesterYear", "Select a valid semester.");

            if (Input.StudyLoad != null)
            {
                var ext = Path.GetExtension(Input.StudyLoad.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    ModelState.AddModelError("Input.StudyLoad", "Only PDF, JPG or PNG files are allowed.");
                else if (Input.StudyLoad.Length == 0)
                    ModelState.AddModelError("Input.StudyLoad", "The file is empty.");
                else if (Input.StudyLoad.Length > MaxFileBytes)
                    ModelState.AddModelError("Input.StudyLoad", "The file must be 5 MB or smaller.");
            }

            if (!ModelState.IsValid)
            {
                Prepare();
                return Page();
            }

            // 1. Create the login account
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.LeaderName.Trim()
            };

            var created = await _users.CreateAsync(user, Input.Password);
            if (!created.Succeeded)
            {
                foreach (var error in created.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                Prepare();
                return Page();
            }

            string? storedPath = null;
            try
            {
                var roleResult = await _users.AddToRoleAsync(user, AppRoles.Student);

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ",
                        roleResult.Errors.Select(e => e.Description));

                    throw new Exception($"Role assignment failed: {errors}");
                }

                // 2. Save the study load OUTSIDE wwwroot so it is not publicly reachable
                var file = Input.StudyLoad!;
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var folder = Path.Combine(_env.ContentRootPath, "App_Data", "StudyLoads");
                Directory.CreateDirectory(folder);
                var storedName = $"{Guid.NewGuid():N}{ext}";
                storedPath = Path.Combine(folder, storedName);
                await using (var stream = new FileStream(storedPath, FileMode.Create))
                    await file.CopyToAsync(stream);

                var originalName = Path.GetFileName(file.FileName);
                if (originalName.Length > 200) originalName = originalName[^200..];

                // 3. Create the research group (it shows on the masterfile as Pending)
                var group = new ResearchGroup
                {
                    TrackingNo = await BuildNextTrackingNoAsync(),
                    Title = Input.ResearchTitle.Trim(),
                    CourseCode = Input.CourseCode,
                    Section = Input.Section.Trim(),
                    Adviser = Input.Adviser.Trim(),
                    SemesterYear = Input.SemesterYear,
                    StudyLoadFileName = originalName,
                    StudyLoadStoredName = storedName,
                    LeaderUserId = user.Id,
                    Status = GroupStatus.Pending
                };

                group.Members.Add(new GroupMember { Name = Input.LeaderName.Trim(), IsLeader = true });
                foreach (var n in names)
                    group.Members.Add(new GroupMember { Name = n });

                _db.Add(group);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("REGISTRATION ERROR:");
                Console.WriteLine(ex.ToString());

                if (storedPath != null && System.IO.File.Exists(storedPath))
                    System.IO.File.Delete(storedPath);

                await _users.DeleteAsync(user);

                ModelState.AddModelError(
                    string.Empty,
                    $"Registration failed: {ex.Message}");

                Prepare();
                return Page();
            }

            await _signIn.SignInAsync(user, isPersistent: false);
            TempData["Message"] = "Registration complete. Your research group has been submitted.";
            return LocalRedirect("~/");
        }

        private void Prepare()
        {
            CourseCodes = Courses.Select(c => new SelectListItem(c.Label, c.Code)).ToList();
            SemesterYears = Semesters.Select(s => new SelectListItem(s, s)).ToList();

            // Preset: the leader plus 2 member rows (3 people in total)
            Input.MemberNames ??= new List<string>();
            while (Input.MemberNames.Count < 2) Input.MemberNames.Add("");
        }

        private async Task<string> BuildNextTrackingNoAsync()
        {
            var last = await _db.Set<ResearchGroup>()
                .OrderByDescending(g => g.TrackingNo)
                .Select(g => g.TrackingNo)
                .FirstOrDefaultAsync();

            var number = int.TryParse(last, out var v) ? v : 0;
            return (number + 1).ToString("D6");
        }
    }
}