using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.User;

namespace Lionsgate_setup.src.model.Session
{
    public class Session
    {
        [Key]
        public string? SessionId { get; set; }
        public required int BSN { get; set; }
        [ForeignKey("BSN")]
        public required AppUser User { get; set; } // Navigatieproperty naar User
        public DateTime SessionEnd { get; set; }
        public required string UserName { get; set; } // Add this property
    }
}