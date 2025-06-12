using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    [PersonalData]
    public string NombreCompleto { get; set; }

    [PersonalData]
    public string Celular { get; set; }
}