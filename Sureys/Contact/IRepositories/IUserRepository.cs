using Surveys.Dto;
using Surveys.Entities;
namespace Surveys.Contact.IRepositories
{
    public interface IUserRepository
    {
        public UserDto? GetUserByUsername(string username, string password);
        public User? GetUserById(int userid);
    }
}
