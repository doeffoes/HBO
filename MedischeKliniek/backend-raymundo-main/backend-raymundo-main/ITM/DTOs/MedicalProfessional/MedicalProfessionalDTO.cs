namespace DTOs.MedicalProfessional;

public record MedicalProfessionalDTO
{
    public required string FirstName;
    public required string LastName;
    public int BIGNumber;
    public required string Specialties;
    public required decimal ReviewRating;
    public required string ContactEmail;
    public required string OfficePhone;
}
