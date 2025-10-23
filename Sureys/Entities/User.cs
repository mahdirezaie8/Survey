using Surveys.enums;

namespace Surveys.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public RoleEnum Role { get; set; }
        public List<Vote>? Votes { get; set; }
        public List<Survey>? CreatedSurveys { get; set; }
    }
}
