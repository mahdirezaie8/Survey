using Surveys.Contact.IRepositories;
using Surveys.Contact.IServices;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Repositories;

namespace Surveys.Services
{
    public class VoteService: IVoteService
    {
        IVoteRepository voteRepository = new VoteRepository();
        public int CreateVote(VoteDto voteDto, int surveyid)
        {
                var newvote = new Vote
                {
                    OptionId = voteDto.OptionId,
                    QuestionId = voteDto.QuestionId,
                    UserId = voteDto.UserId,
                    VotedAt = DateTime.Now,
                };
                voteRepository.Add(newvote);
                return newvote.Id;
        }
        public bool GetVoteQuestionUser(int userid, int questionid)
        {
            return voteRepository.GetVoteQuestionUser(userid, questionid);
        }
        public bool GetVoteUser(int userid, int surveyid)
        {
            return voteRepository.GetVoteUser(userid, surveyid);
        }
        public List<showListUserDto> GetListVoteUser(int surveyid)
        {
            var list=voteRepository.GetListVoteUser(surveyid);
            if (list.Count() > 0)
            {
                return list;
            }
            else
                throw new Exception("list not exist");
        }
        public int GetcountVoteUser(int surveyid)
        {
            return voteRepository.GetcountVoteUser(surveyid);
        }
        public List<ShowCountVoteOption> NumberOfVoteOption(int questionid)
        {
            var list=voteRepository.NumberOfVoteOption(questionid);
            if (list.Count() > 0)
            {
                return list;
            }
            else
                throw new Exception("list not exist");
        }
    }
}
