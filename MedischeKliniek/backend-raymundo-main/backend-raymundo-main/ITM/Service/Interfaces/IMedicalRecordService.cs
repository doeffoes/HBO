using DTOs.MedicalRecord;

namespace Service.Interfaces;

public interface IMedicalRecordService
{
    Task<MedicalRecordDTO?> GetMedicalRecordByPatientBSN(int patientBSN);
}
