using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.MedicalProfessionals;

namespace ITM.Mappers
{
    public static class MedicalProfessionalMapper
    {
        public static MedicalProfessionalDto ToMedicalProfessionalDto(this MedicalProfessional medicalProfessionalModel)
        {
            return new MedicalProfessionalDto
            {
                BIGNumber = medicalProfessionalModel.BIGNumber,
                YearsOfExperience = medicalProfessionalModel.YearsOfExperience,
                User = medicalProfessionalModel.User.ToUserDto()
            };
        }
    }
}