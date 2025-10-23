using Surveys.Contact.IRepositories;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Infrastructure;

namespace Surveys.Repositories
{
    public class QuestionRepository: IQuestionRepository
    {
        AppDbContext _appDbContext = new AppDbContext();
        public void Add(Question question)
        {
            _appDbContext.questions.Add(question);
            _appDbContext.SaveChanges();
        }
        public List<ShowListQuestionDto> GetList(int Surveyid)
        {
            var questions = _appDbContext.questions.Where(q => q.SurveyId == Surveyid).Select(q => new ShowListQuestionDto
            {
                Id = q.Id,
                QuestionText = q.Text,
                Options = q.Options.Select(o => new OptionDto
                {
                    Id = o.Id,
                    OptionText = o.Text,
                }).ToList()
            }).ToList();
            return questions;
        }
        public bool CorrectQuestionOption(int questionid, int optionid,int surveyid)
        {
            return _appDbContext.questions
                .Any(q => q.SurveyId==surveyid
                &&q.Id == questionid 
                && q.Options
                .Any(o => o.Id == optionid));
        }
        public List<ListAllQuestionDto> GetAllQuestion()
        {
            var questions = _appDbContext.questions
                .Select(q => new ListAllQuestionDto
                {
                    Id = q.Id,
                    QuestionText = q.Text,
                }).ToList();
            return questions;
        }
    }
}
