using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.Passwords;

public class Passwords
{
    [Key]
    public int PasswordId { get; set; }
    public required int BSN { get; set; } // BSN van de gebruiker

    [Key, ForeignKey("BSN")]
    public required User.User User { get; set; }

    [Required]
    [MaxLength(128)]
    public required string PasswordHash { get; set; }

    [Required]
    [MaxLength(32)]
    public required string Salt { get; set; }

    [Required]
    public int Current { get; set; } = 1;
}
