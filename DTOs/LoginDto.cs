using System.ComponentModel.DataAnnotations;

namespace AuthServiceProject.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "The username must be supplied")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "The password must be supplied")]
    public string Password { get; set; } = "";
}