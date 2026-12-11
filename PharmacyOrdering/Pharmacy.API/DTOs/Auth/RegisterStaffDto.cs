using System.ComponentModel.DataAnnotations;
using Pharmacy.API.Models;

namespace Pharmacy.API.DTOs.Auth;

public class RegisterStaffDto : RegisterDto
{
    [Required]
    [RegularExpression($"^({UserRoles.Pharmacist}|{UserRoles.Admin})$", ErrorMessage = "Role must be 'Pharmacist' or 'Admin'.")]
    public string Role { get; set; } = UserRoles.Pharmacist;
}
