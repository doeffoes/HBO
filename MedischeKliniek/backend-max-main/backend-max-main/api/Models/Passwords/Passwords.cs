using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.User;

namespace Lionsgate_setup.src.model.Passwords;

public class Passwords
{
    public int PasswordId { get; set; } // Unieke identificatie van het wachtwoord
    public required int BSN { get; set; } // BSN van de gebruiker

    [Key, ForeignKey(nameof(User))]
    public int UserBsn { get; set; }
    public required AppUser User { get; set; } // Verwijzing naar User

    [Required]
    [MaxLength(128)]
    public required string PasswordHash { get; set; } // Opslag van het gehashte wachtwoord

    [Required]
    public int Current { get; set; } = 1; // Huidig wachtwoord-indicator
}
