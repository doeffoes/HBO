using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.Patients;

namespace ITM.Mappers
{
    public static class PatientMapper
    {
        public static PatientDto ToPatientDto(this Patient patientModel)
        {
            return new PatientDto
            {
                BSN = patientModel.BSN,
                Allergies = patientModel.Allergies,
                Height = patientModel.Height,
                User = patientModel.User.ToUserDto()
            };
        }
    }
}