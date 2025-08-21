using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.Session;

public class Session
{
    [Key]
    public string? SessionId { get; set; }
    public required int BSN { get; set; }
    [ForeignKey("BSN")]
    public required User.User User { get; set; } // Navigatieproperty naar User
    public DateTime SessionEnd { get; set; }
    public required string UserName { get; set; }
}
