using Surveys.Contact.IRepositories;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Infrastructure;

namespace Surveys.Repositories
{
    public class VoteRepository: IVoteRepository
    {
        AppDbContext _appDbContext=new AppDbContext();
        public void Add(Vote vote)
        {
            _appDbContext.Votes.Add(vote);
            _appDbContext.SaveChanges();
        }
        public bool GetVoteUser(int userid,int surveyid)
        {
            return _appDbContext.Votes.Any(v => v.UserId == userid && v.Question.SurveyId == surveyid);
        }
        public bool GetVoteQuestionUser(int userid, int questionid)
        {
            return _appDbContext.Votes.Any(v => v.UserId == userid && v.QuestionId==questionid);
        }
        public bool GetVoteSurvey(int surveyid)
        {
            return _appDbContext.Votes.Any(v => v.Question.SurveyId == surveyid);
        }
      public List<showListUserDto> GetListVoteUser(int surveyid)
        {
            var list = _appDbContext.Votes
                .Where(v => v.Question.SurveyId == surveyid)
                .Select(v => new showListUserDto
                {
                    Id=v.UserId,
                    Name=v.User.Name,
                    Role=v.User.Role,
                }).Distinct().ToList();
            return list;
        }
        public int GetcountVoteUser(int surveyid)
        {
           return _appDbContext.Votes
                .Where(v => v.Question.SurveyId == surveyid)
                .Select(v => v.UserId).Distinct().Count();
        }
        public int CountVoteQuestion(int questionid)
        {
            return _appDbContext.Votes
                .Where(v => v.QuestionId==questionid)
                .Select(v => v.UserId).Distinct().Count();
        }
        public List<ShowCountVoteOption> NumberOfVoteOption(int questionid)
        {
            int total = CountVoteQuestion(questionid);
            var countoption = _appDbContext.Votes
                .Where(v => v.QuestionId == questionid)
                .GroupBy(v => v.OptionId)
                .Select(v => new ShowCountVoteOption
                {
                    Id =v.Key,
                    Count = v.Select(v => v.UserId).Distinct().Count(),
                    Percentage= (double)v.Select(v => v.UserId).Distinct().Count()*100/total,
                }).OrderByDescending(v=>v.Count).ToList();
            return countoption;
        }
    }
}
