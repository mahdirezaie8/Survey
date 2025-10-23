using Surveys.Contact.IRepositories;
using Surveys.Contact.IServices;
using Surveys.Dto;
using Surveys.Repositories;

namespace Surveys.Services
{
    public class UserService: IUserService
    {

        IUserRepository UserRepository=new UserRepository();
        public UserDto Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new Exception("please fill in the fields");
            }
            else
            {
                var user = UserRepository.GetUserByUsername(username,password);
                if (user != null)
                {
                            var newuser = new UserDto()
                            {
                                Id = user.Id,
                                Role = user.Role,
                            };
                            return newuser;
                }
                else
                {
                    throw new Exception("user not found");
                }
            }
        }
    }
}
