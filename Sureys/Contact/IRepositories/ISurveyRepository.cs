using Surveys.Dto;
using Surveys.Entities;
namespace Surveys.Contact.IRepositories
{
    public interface ISurveyRepository
    {
        public void Add(Survey survey);
        public SurveyDto? GetSurveyByTitle(string title);
        public bool GetSurveyByID(int id);
        public int GetSurveyIdByQuestion(int questionId);
        public List<ShowListSurveyDto>? GetListSurvey();
        public void Delete(int surveyid);
    }
}
