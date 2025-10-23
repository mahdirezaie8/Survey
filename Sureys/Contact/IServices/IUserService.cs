using Surveys.Dto;

namespace Surveys.Contact.IServices
{
    public interface IUserService
    {
        public UserDto Login(string username, string password);
    }
}
