using ITM.Dtos;
using Lionsgate_setup.src.model.User;

namespace ITM.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToUserDto(this AppUser userModel)
        {
            return new UserDto
            {
                BSN = userModel.BSN,
                FirstName = userModel.FirstName,
                MiddleNames = userModel.MiddleNames!,
                LastName = userModel.LastName,
                DateOfBirth = userModel.DateOfBirth,
            };
        }

        public static AppUser ToUserModel(this RegisterDto registerDto)
        {
            return new AppUser
            {
                BSN = registerDto.BSN,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.UserName,
                ProfilePicture = registerDto.ProfilePicture,
                PhoneNumber = registerDto.PhoneNumber,
                StreetName = registerDto.StreetName,
                AddressNumber = registerDto.AddressNumber,
                City = registerDto.City,
                PostalCode = registerDto.PostalCode,
                CountryOfResidence = registerDto.CountryOfResidence,
                InsurancePolicy = registerDto.InsurancePolicy,
                UserType = registerDto.UserType
            };
        }
    }
}