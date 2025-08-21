using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.Prescription;

namespace ITM.Mappers
{
    public static class PrescriptionMapper
    {
        public static PrescriptionDto ToPrescriptionDto(this Prescription prescriptionModel)
        {
            return new PrescriptionDto
            {
                PrescriptionId = prescriptionModel.PrescriptionId,
                MedicalProfessionalBSN = prescriptionModel.MedicalProfessionalBSN,
                PatientBSN = prescriptionModel.PatientBSN,
                MedicationId = prescriptionModel.MedicationId,
                Frequency = prescriptionModel.Frequency,
                Duration = prescriptionModel.Duration,
                PharmacyInformation = prescriptionModel.PharmacyInformation,
                DateOfIssue = prescriptionModel.DateOfIssue,
                StartTraject = prescriptionModel.StartTraject,
                EndTraject = prescriptionModel.EndTraject,
                patient = prescriptionModel.Patient?.ToPatientDto(),
                medicalProfessional = prescriptionModel.MedicalProfessional?.ToMedicalProfessionalDto(),
                medication = prescriptionModel.Medication?.ToMedicationDto()
            };
        }
    }
}