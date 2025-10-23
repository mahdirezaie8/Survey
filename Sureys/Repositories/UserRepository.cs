using Surveys.Contact.IRepositories;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Infrastructure;
using System;

namespace Surveys.Repositories
{
    public class UserRepository: IUserRepository
    {
        AppDbContext _appDbContext=new AppDbContext();
        public UserDto? GetUserByUsername(string username,string password)
        {
            return _appDbContext.Users.Where(u => u.Username == username&&u.Password==password).Select(u=>new UserDto()
            {
                Id = u.Id,
                Role = u.Role,
            }).FirstOrDefault();
        }
        public User? GetUserById(int userid)
        {
            return _appDbContext.Users.Where(u => u.Id == userid).FirstOrDefault();
        }
    }
}
