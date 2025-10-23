using Surveys.Dto;
using Surveys.Entities;
namespace Surveys.Contact.IRepositories
{
    public interface IVoteRepository
    {
        public void Add(Vote vote);
        public bool GetVoteUser(int userid, int surveyid);
        public bool GetVoteQuestionUser(int userid, int questionid);
        public bool GetVoteSurvey(int surveyid);
        public List<showListUserDto> GetListVoteUser(int surveyid);
        public int GetcountVoteUser(int surveyid);
        public int CountVoteQuestion(int questionid);
        public List<ShowCountVoteOption> NumberOfVoteOption(int questionid);
    }
}
