using Surveys.Dto;
using Surveys.Entities;

namespace Surveys.Contact.IServices
{
    public interface ISurveyService
    {
        public int CreateServey(SurveyDto surveydto);
        public List<ShowListSurveyDto> GetListSurvey();
        public void DeleteSurvey(int surveyid);
    }
}
