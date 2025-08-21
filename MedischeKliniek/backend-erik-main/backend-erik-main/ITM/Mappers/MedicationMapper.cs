using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model;

namespace ITM.Mappers
{
    public static class MedicationMapper
    {
        public static MedicationDto ToMedicationDto(this Medication medicalProfessionalModel)
        {
            return new MedicationDto
            {
                Name = medicalProfessionalModel.Name,
                ScientificName = medicalProfessionalModel.ScientificName,
                Type = medicalProfessionalModel.Type,
                Brand = medicalProfessionalModel.Brand,
                Dosage = medicalProfessionalModel.Dosage,
                Amount = medicalProfessionalModel.Amount
            };
        }
    }
}