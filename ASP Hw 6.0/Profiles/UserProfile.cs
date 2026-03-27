using ASPHw6._0.DTO;
using ASPHw6._0.Models;
using AutoMapper;

namespace ASPHw6._0.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserReadDTO>();
            CreateMap<UserCreateDTO, User>();
        }
    }
}
