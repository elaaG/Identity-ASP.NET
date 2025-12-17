using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string City { get; set; }
}