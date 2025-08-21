using DataAccess.Entities.MedicalRecord;

namespace DataAccess.Repositories.Interfaces;

public interface IMedicalRecordRepository
{
    Task<MedicalRecord?> GetMedicalRecordByPatientBSN(int patientBSN);
    Task<List<MedicalRecord>> GetAllMedicalRecords();
}
