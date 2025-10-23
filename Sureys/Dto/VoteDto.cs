using Surveys.Entities;

namespace Surveys.Dto
{
    public class VoteDto
    {
        public int UserId { get; set; }
        public int QuestionId { get; set; }
        public int OptionId { get; set; }
    }
}
