using Surveys.Dto;
namespace Surveys.Contact.IServices
{
    public interface IQuestionService
    {
        public int CreateQuestion(QuestionDto questiondto);
        public List<ShowListQuestionDto> GetListQuestions(int surveyid);
        public bool CorrectQuestionOption(int questionid, int optionid, int surveyid);
        public List<ListAllQuestionDto> GetAllQuestion();
    }
}
