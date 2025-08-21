namespace api.Dtos
{
    public class UserDto
    {
        public int BSN { get; set; } = 0;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleNames { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
    }
}
