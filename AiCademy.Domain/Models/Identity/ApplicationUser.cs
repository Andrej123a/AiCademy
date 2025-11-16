using Microsoft.AspNetCore.Identity;

namespace AiCademy.Domain.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public ICollection<Course>? UserCourses { get; set; }
    }
}
