using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceProject.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "The first name cannot ba blank.")]
    [StringLength(maximumLength:40,MinimumLength = 3,ErrorMessage = "The length of the first name must be between 3-40.")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "The first name cannot ba blank.")]
    [StringLength(maximumLength:40,MinimumLength = 3,ErrorMessage = "The length of the last name must be between 3-40.")]
    public string? LastName { get; set; }
    
    [Required(ErrorMessage = "The password must be supplied.")]
    public string? Password { get; set; }
    
    [Required(ErrorMessage = "The email address must be supplied.")]
    [EmailAddress]
    [Remote(action:"IsEmailAvailable",controller:"Account")]
    public string? Email { get; set; }
    
    [Required]
    [RegularExpression("^09[0-9]{9}$")]
    [Remote(action:"IsPhoneNumberAvailable",controller:"Account")]
    public string? PhoneNumber { get; set; }
}