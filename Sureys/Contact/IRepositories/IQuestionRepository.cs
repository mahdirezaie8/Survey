using Surveys.Dto;
using Surveys.Entities;
namespace Surveys.Contact.IRepositories
{
    public interface IQuestionRepository
    {
        public void Add(Question question);
        public List<ShowListQuestionDto> GetList(int Surveyid);
        public bool CorrectQuestionOption(int questionid, int optionid, int surveyid);
        public List<ListAllQuestionDto> GetAllQuestion();
    }
}
