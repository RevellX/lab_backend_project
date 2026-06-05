using Microsoft.AspNetCore.Identity;

namespace Infrastructure.EntityFramework.Entities;

public class AppUser:  IdentityUser
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string FullName { get; set; }
    // public required string Email { get; set; }̣
    public required string Department { get; set; }
    // public required SystemUserStatus Status { get; set; }
    public DateTime CreatedAt { get; set;  }
    public DateTime? LastLoginAt { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
	    
    public void Activate()
    {
        // zaimplemen metodę, aby zmienịała System status tylko
        // wtedy, gdy obecny jest Inactive
    }
	
    public void Deactivate(DateTime now)
    {
        // zaimplementuj metode, aby zmieniała SystemStatus tylko
        // wtedy, gdt obecny status jest Active
        // po zmianie statusu należy zaktualizować DeactivatedAt na obecny czas   
    }
}