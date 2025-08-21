using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.User;

namespace Lionsgate_setup.src.model.Logs;

public class Logs
{
    [Key]
    public int LogId { get; set; } // Primaire sleutel

    public required int BSN { get; set; } 
    
    [ForeignKey("BSN")]
    public required AppUser User { get; set; } // Verwijzing naar User

    [Required]
    public required string LogContent { get; set; } // Inhoud van het logboek

    [Required]
    public DateTime Timestamp { get; set; } // Tijdstempel van het logboek
}
