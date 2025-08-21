

namespace DataAccess.Repositories.Interfaces;

public interface IMedicalProfessionalRepository
{
    Task<List<Entities.MedicalProfessional.MedicalProfessional>> GetMedicalProfessionalsByPatientBSN(int patientBSN);

}
