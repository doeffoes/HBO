using DataAccess.Entities.MedicalRecord;
using DataAccess.Entities.MedicalProfessional;
using DataAccess.Entities.User;
using DTOs.MedicalProfessional;
using DTOs.MedicalRecord;
using DTOs.User;
using DTOs.Register;
using DTOs.NewUser;

namespace Helpers;

public static class MappingHelper
{
    public static MedicalRecordDTO MapToMedicalRecordDTO(MedicalRecord medicalRecord)
    {
        return new MedicalRecordDTO
        {
            PatientName = $"{medicalRecord.Patient.User.FirstName} {medicalRecord.Patient.User.LastName}",
            MedicalProfessionalName = $"{medicalRecord.MedicalProfessional.User.FirstName} {medicalRecord.MedicalProfessional.User.LastName}",
            PatientBSN = medicalRecord.PatientBSN,
            DateOfRecord = medicalRecord.DateOfRecord,
            Diagnosis = medicalRecord.Diagnosis,
            Treatment = medicalRecord.Treatment,
            MedicationsPrescribed = medicalRecord.MedicationsPrescribed,
            TestResults = medicalRecord.TestResults,
            FollowUpRecommendations = medicalRecord.FollowUpRecommendations
        };
    }

    public static MedicalProfessionalDTO MapToMedicalProfessionalDTO(MedicalProfessional medicalProfessional)
    {
        return new MedicalProfessionalDTO
        {
            FirstName = medicalProfessional.User.FirstName,
            LastName = medicalProfessional.User.LastName,
            BIGNumber = medicalProfessional.BIGNumber,
            Specialties = medicalProfessional.Specialties,
            ReviewRating = medicalProfessional.ReviewRating,
            ContactEmail = medicalProfessional.ContactEmail,
            OfficePhone = medicalProfessional.OfficePhone
        };
    }

    public static User MapToUser(RegisterDTO registerDTO)
    {
        return new User
        {
            BSN = registerDTO.BSN,
            FirstName = registerDTO.FirstName!,
            LastName = registerDTO.LastName!,
            UserName = registerDTO.UserName!,
            ProfilePicture = registerDTO.ProfilePicture ?? "default.jpg",
            StreetName = registerDTO.StreetName!,
            AddressNumber = registerDTO.AddressNumber!,
            City = registerDTO.City!,
            PostalCode = registerDTO.PostalCode!,
            CountryOfResidence = registerDTO.CountryOfResidence!,
            InsurancePolicy = registerDTO.InsurancePolicy!,
            UserType = registerDTO.UserType!,
            PhoneNumber = registerDTO.PhoneNumber,
            Province = registerDTO.Province
        };
    }

    public static UserDTO MapToUserDTO(User user)
    {
        return new UserDTO
        {
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserType = user.UserType,
            ProfilePicture = user.ProfilePicture,
            PhoneNumber = user.PhoneNumber,
            StreetName = user.StreetName,
            AddressNumber = user.AddressNumber,
            City = user.City,
            PostalCode = user.PostalCode,
            CountryOfResidence = user.CountryOfResidence,
            InsurancePolicy = user.InsurancePolicy,
            Province = user.Province
        };
    }

    public static User MapToUserFromDTO(UserDTO userDTO)

    {

        return new User
        {
            UserName = userDTO.UserName!,
            FirstName = userDTO.FirstName!,
            LastName = userDTO.LastName!,
            UserType = userDTO.UserType!,
            ProfilePicture = userDTO.ProfilePicture!,
            PhoneNumber = userDTO.PhoneNumber!,
            StreetName = userDTO.StreetName!,
            AddressNumber = userDTO.AddressNumber!,
            City = userDTO.City!,
            PostalCode = userDTO.PostalCode!,
            CountryOfResidence = userDTO.CountryOfResidence!,
            InsurancePolicy = userDTO.InsurancePolicy!,
            Province = userDTO.Province
        };

    }

    public static NewUserDTO MapToNewUserDTO(User user)
    {
        return new NewUserDTO
        {
            UserName = user.UserName
        };
    }
}
