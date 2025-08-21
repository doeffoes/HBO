using System;
using DTOs.MedicalProfessional;

namespace Service.Interfaces;

public interface IMedicalProfessionalService
{
    Task<List<MedicalProfessionalDTO>> GetMedicalProfessionalsByPatientBSN(int patientBSN);
}
