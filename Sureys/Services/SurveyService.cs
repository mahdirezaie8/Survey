using Surveys.Contact.IRepositories;
using Surveys.Contact.IServices;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Repositories;

namespace Surveys.Services
{
    public class SurveyService: ISurveyService
    {
        ISurveyRepository _surveyRepository=new SurveyRepository();
        IVoteRepository _voteRepository = new VoteRepository();
        public int CreateServey(SurveyDto surveydto)
        {
            if (string.IsNullOrEmpty(surveydto.Title))
            {
                throw new Exception("the title is null");
            }
            else
            {
                var oldsurvey=_surveyRepository.GetSurveyByTitle(surveydto.Title);
                {
                    if(oldsurvey == null)
                    {
                        var survey = new Survey()
                        {
                            CreatedByUserId = surveydto.CreatedByUserId,
                            Title = surveydto.Title,
                            CreatedAt = DateTime.Now,
                        };
                        _surveyRepository.Add(survey);
                        return survey.Id;
                    }
                    else
                        throw new Exception("this title exist");
                }
                
            }
        }
        public List<ShowListSurveyDto> GetListSurvey()
        {
           var list= _surveyRepository.GetListSurvey();
            if (list.Count() > 0)
            {
                return list;
            }
            else
                throw new Exception("list not exist");
        }
        public void DeleteSurvey(int surveyid)
        {
            bool result=_voteRepository.GetVoteSurvey(surveyid);
            if (result)
            {
                _surveyRepository.Delete(surveyid);
            }
            else
                throw new Exception("this poll has no votes");
        }
    }
}
