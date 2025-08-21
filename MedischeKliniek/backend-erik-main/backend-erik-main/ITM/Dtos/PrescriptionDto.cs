namespace ITM.Dtos
{
    public class PrescriptionDto
    {
        public int PrescriptionId { get; set; }
        public int PatientBSN { get; set; } = 0;
        public int MedicalProfessionalBSN { get; set; } = 0;
        public int MedicationId { get; set; }
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string PharmacyInformation { get; set; } = string.Empty;

        public DateTime DateOfIssue { get; set; } = DateTime.Now;
        public DateTime? StartTraject { get; set; }
        public DateTime? EndTraject { get; set; }

        public PatientDto? patient { get; set; }
        public MedicalProfessionalDto? medicalProfessional { get; set; }
        public MedicationDto? medication { get; set; }
    }
}