namespace ITM.Dtos
{
    public class MedicalProfessionalDto
    {
        public int BIGNumber { get; set; } = 0;
        public int YearsOfExperience { get; set; } = 0;
        public UserDto User { get; set; } = new UserDto();
    }
}