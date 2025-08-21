using ITM.Dtos;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.User;

namespace ITM.Tests.Helpers
{
    public static class TestDataHelper
    {
        public static AppUser CreateTestUser(
            int bsn = 123456789,
            string username = "testuser",
            UserType userType = UserType.Patient)
        {
            return new AppUser
            {
                BSN = bsn,
                UserName = username,
                FirstName = "Test",
                LastName = "User",
                UserType = userType,
                ProfilePicture = "default.jpg",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123"
            };
        }

        public static Passwords CreateTestPassword(AppUser user, string hashedPassword = "hashedPassword")
        {
            return new Passwords
            {
                BSN = user.BSN,
                PasswordHash = hashedPassword,
                User = user
            };
        }

        public static RegisterDto CreateTestRegisterDto(
        int bsn = 123456789,
        string username = "testuser",
        string password = "Test123!",
        UserType userType = UserType.Patient)
        {
            return new RegisterDto
            {
                BSN = bsn,
                UserName = username,
                Password = password,
                FirstName = "Test",
                LastName = "User",
                ProfilePicture = "default.jpg",
                PhoneNumber = 612345678,
                StreetName = "Test Street",
                AddressNumber = "123",
                City = "Test City",
                PostalCode = "1234AB",
                CountryOfResidence = "Netherlands",
                InsurancePolicy = "POL123",
                UserType = userType
            };
        }
    }
}