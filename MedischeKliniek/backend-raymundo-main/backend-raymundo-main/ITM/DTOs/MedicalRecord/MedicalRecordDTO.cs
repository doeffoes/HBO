namespace DTOs.MedicalRecord;

public record class MedicalRecordDTO
{
    public int PatientBSN { get; set; }
    public required string PatientName { get; set; } // Samengesteld uit patient data
    public required string MedicalProfessionalName { get; set; } // Samengesteld uit medical professional data
    public DateTime DateOfRecord { get; set; }
    public required string Diagnosis { get; set; }
    public required string Treatment { get; set; }
    public string? MedicationsPrescribed { get; set; }
    public string? TestResults { get; set; }
    public string? FollowUpRecommendations { get; set; }
}
