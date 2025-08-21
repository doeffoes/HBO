
using System.ComponentModel.DataAnnotations;


namespace DataAccess.Entities.AppLogs;

public class Logs
{
    [Key]
    public int LogId { get; set; }

    [Required]
    public int UserId { get; set; } // Verwijzing naar User

    [Required]
    public required string LogContent { get; set; }

    [Required]
    public DateTime Timestamp { get; set; }
}
