using Microsoft.AspNetCore.Identity;

namespace ResearchTrack.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
}

public static class AppRoles
{
    public const string Student = "Student";
    public const string Staff = "Research Staff";
    public const string Admin = "Administrator";
}
