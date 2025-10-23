using Surveys.Dto;
using Surveys.Entities;
using Surveys.Repositories;

namespace Surveys.Contact.IServices
{
    public interface IVoteService
    {
        public int CreateVote(VoteDto voteDto, int surveyid);
        public bool GetVoteQuestionUser(int userid, int questionid);
        public bool GetVoteUser(int userid, int surveyid);
        public List<showListUserDto> GetListVoteUser(int surveyid);
        public int GetcountVoteUser(int surveyid);
        public List<ShowCountVoteOption> NumberOfVoteOption(int questionid);
    }
}
