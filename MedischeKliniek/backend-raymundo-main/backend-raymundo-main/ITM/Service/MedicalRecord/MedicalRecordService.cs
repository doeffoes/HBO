using DTOs.MedicalRecord;
using Service.Interfaces;
using DataAccess.Repositories.Interfaces;
using Helpers;

namespace Service.MedicalRecord;

public class MedicalRecordService(IMedicalRecordRepository medicalRecordRepository) : IMedicalRecordService
{
    private readonly IMedicalRecordRepository _medicalRecordRepository = medicalRecordRepository;

    public async Task<MedicalRecordDTO?> GetMedicalRecordByPatientBSN(int patientBSN)
    {
        var medicalRecord = await _medicalRecordRepository.GetMedicalRecordByPatientBSN(patientBSN);

        if (medicalRecord != null)
        {
            return MappingHelper.MapToMedicalRecordDTO(medicalRecord);
        }
        else
        {
            throw new KeyNotFoundException("Medical records not found");
        }
    }
}
