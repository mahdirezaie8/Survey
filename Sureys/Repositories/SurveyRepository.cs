using Microsoft.EntityFrameworkCore;
using Surveys.Contact.IRepositories;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Infrastructure;

namespace Surveys.Repositories
{
    public class SurveyRepository: ISurveyRepository
    {
        AppDbContext _appDbContext=new AppDbContext();
        public void Add(Survey survey)
        {
            _appDbContext.Surveys.Add(survey);
            _appDbContext.SaveChanges();
        }
        public SurveyDto? GetSurveyByTitle(string title)
        {
            var survey=_appDbContext.Surveys
                .Where(s=>s.Title==title)
                .Select(s=>new SurveyDto
            {
Title = s.Title,
CreatedByUserId=s.CreatedByUserId,
            }).FirstOrDefault();
            return survey;
        }
        public bool GetSurveyByID(int id)
        {
            return _appDbContext.Surveys.Any(s => s.Id == id);
        }
        public int GetSurveyIdByQuestion(int questionId)
        {
            var Survey=_appDbContext.Surveys
                .Include(s=>s.Questions)
                .FirstOrDefault(s => s.Questions
                .Any(q => q.Id == questionId));
            return Survey?.Id ?? 0;
        }
        public List<ShowListSurveyDto>? GetListSurvey()
        {
            return _appDbContext.Surveys
                .Select(s=>new ShowListSurveyDto
            {
                    Id = s.Id,
                    Title = s.Title,
            }).ToList();
        }
        public void Delete(int surveyid)
        {
            var survey= _appDbContext.Surveys.FirstOrDefault(s=>s.Id == surveyid);
            if (survey != null)
            {
                _appDbContext.Surveys.Remove(survey);
                _appDbContext.SaveChanges();
            }
            else
                throw new Exception("survey not found");
        }
    }
}
