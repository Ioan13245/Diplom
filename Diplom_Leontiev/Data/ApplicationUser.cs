using Diplom_Leontiev.Data.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Diplom_Leontiev.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime DateBirth { get; set; }
    public string? Phone { get; set; }
    public int KvalificationId { get; set; }
    public Kvalification? Kvalification { get; set; }

}
