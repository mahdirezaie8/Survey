using Surveys.enums;

namespace Surveys.Dto
{
    public class showListUserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public RoleEnum Role { get; set; }
    }
}
