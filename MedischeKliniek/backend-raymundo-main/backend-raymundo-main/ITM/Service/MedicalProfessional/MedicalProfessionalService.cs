using DTOs.MedicalProfessional;
using Service.Interfaces;
using Helpers;


namespace Service.MedicalProfessional;

public class MedicalProfessionalService(DataAccess.Repositories.Interfaces.IMedicalProfessionalRepository medicalProfessionalRepository) : IMedicalProfessionalService
{
    private readonly DataAccess.Repositories.Interfaces.IMedicalProfessionalRepository _medicalProfessionalRepository = medicalProfessionalRepository;

    public async Task<List<MedicalProfessionalDTO>> GetMedicalProfessionalsByPatientBSN(int patientBSN)
    {
        var medicalProfessionals = await _medicalProfessionalRepository.GetMedicalProfessionalsByPatientBSN(patientBSN);

        if (medicalProfessionals.Count != 0)
        {
            return medicalProfessionals.Select(MappingHelper.MapToMedicalProfessionalDTO).ToList();
        }
        else
        {
            throw new KeyNotFoundException("Medical professionals not found");
        }
    }
}
