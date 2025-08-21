using DataAccess.Entities.User;
using DTOs.MedicalProfessional;
using DTOs.MedicalRecord;
using DTOs.Register;
using Mapster;
using MedicalProfessionalEntity = DataAccess.Entities.MedicalProfessional.MedicalProfessional;
using MedicalRecordEntity = DataAccess.Entities.MedicalRecord.MedicalRecord;

namespace DataAccess.EntityMappers;

public class MyMapsterRegister : ICodeGenerationRegister
{
    public void Register(CodeGenerationConfig config)
    {

        TypeAdapterConfig<MedicalProfessionalEntity, MedicalProfessionalDTO>.NewConfig()
            .Map(dest => dest.FirstName, src => src.User.FirstName)
            .Map(dest => dest.LastName, src => src.User.LastName)
            .Map(dest => dest.BIGNumber, src => src.BIGNumber)
            .Map(dest => dest.Specialties, src => src.Specialties)
            .Map(dest => dest.ReviewRating, src => src.ReviewRating)
            .Map(dest => dest.ContactEmail, src => src.ContactEmail)
            .Map(dest => dest.OfficePhone, src => src.OfficePhone);

        TypeAdapterConfig<MedicalRecordEntity, MedicalRecordDTO>.NewConfig()
            .Map(dest => dest.PatientName, src => $"{src.Patient.User.FirstName} {src.Patient.User.LastName}")
            .Map(dest => dest.MedicalProfessionalName, src => $"{src.MedicalProfessional.User.FirstName} {src.MedicalProfessional.User.LastName}")
            .Map(dest => dest.PatientBSN, src => src.PatientBSN)
            .Map(dest => dest.DateOfRecord, src => src.DateOfRecord)
            .Map(dest => dest.Diagnosis, src => src.Diagnosis)
            .Map(dest => dest.Treatment, src => src.Treatment)
            .Map(dest => dest.MedicationsPrescribed, src => src.MedicationsPrescribed)
            .Map(dest => dest.TestResults, src => src.TestResults)
            .Map(dest => dest.FollowUpRecommendations, src => src.FollowUpRecommendations);

        TypeAdapterConfig<RegisterDTO, User>.NewConfig()
                .Map(dest => dest.BSN, src => src.BSN)
                .Map(dest => dest.FirstName, src => src.FirstName)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.UserName, src => src.UserName)
                .Map(dest => dest.ProfilePicture, src => src.ProfilePicture ?? "default.jpg")
                .Map(dest => dest.StreetName, src => src.StreetName)
                .Map(dest => dest.AddressNumber, src => src.AddressNumber)
                .Map(dest => dest.City, src => src.City)
                .Map(dest => dest.PostalCode, src => src.PostalCode)
                .Map(dest => dest.CountryOfResidence, src => src.CountryOfResidence)
                .Map(dest => dest.InsurancePolicy, src => src.InsurancePolicy)
                .Map(dest => dest.UserType, src => src.UserType)
                .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
                .Map(dest => dest.Province, src => src.Province);
    }
}
