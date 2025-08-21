using api.Dtos;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.User;

public static class PersonalDataMapper
{
    public static PersonalDataDTO MapToPersonalDataDTO(AppUser user, MedicalProfessional medicalProfessional)
    {
        return new PersonalDataDTO
        {
            PersonalName = $"{user.FirstName} {user.LastName}",
            Age = user.DateOfBirth != null ? ((DateTime.Now.Year - user.DateOfBirth.Year).ToString()) : string.Empty,
            Address = $"{user.StreetName} {user.AddressNumber}, {user.City}, {user.Province}, {user.PostalCode}, {user.CountryOfResidence}",
            PhoneNumber = user.PhoneNumber.ToString(),
            UserName = user.UserName,
            BSN = user.BSN.ToString(),
            DateUpdated = DateTime.Now.ToString("yyyy-MM-dd"),
            EmergencyContactName = user.ICEContactName,
            EmergencyContactPhone = user.ICEContactPhone,
            PrimaryDoctorEmail = medicalProfessional?.OfficePhone ?? "Not available",
            PrimaryDoctorPhone = medicalProfessional?.ContactEmail ?? "Not available"
        };
    }
}
