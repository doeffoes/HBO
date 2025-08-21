using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Entities.Medication;

public class Medication
{
    [Key]
    public int MedicationId { get; set; }

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string ScientificName { get; set; }

    [Required]
    public required string Type { get; set; }

    [Required]
    public required string Brand { get; set; }

    [Required]
    public required string Dosage { get; set; }

    [Required]
    public int Amount { get; set; }
}
