using System;
using System.ComponentModel.DataAnnotations;

namespace DTOs.Login;

public class LoginDTO
{
    [Required]
    public required string Username { get; set; }
    [Required]
    public required string Password { get; set; }
}
