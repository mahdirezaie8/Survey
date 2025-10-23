using Microsoft.Extensions.Options;
using Surveys.Contact.IRepositories;
using Surveys.Contact.IServices;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Repositories;

namespace Surveys.Services
{
    public class QuestionService: IQuestionService
    {
        IQuestionRepository questionRepository=new QuestionRepository();
        IOptionRepository optionRepository=new OptionRepository();
        ISurveyRepository surveyRepository=new SurveyRepository();
        public int CreateQuestion(QuestionDto questiondto)
        {
            bool hasEmpty = questiondto.Options.Any(o => string.IsNullOrWhiteSpace(o.OptionText));
            if (string.IsNullOrEmpty(questiondto.QuestionText) || hasEmpty==true)
            {
                throw new Exception("please fill the fild");
            }
            else
            {
                bool hasempty = surveyRepository.GetSurveyByID(questiondto.SurveyId);
                if (hasempty)
                {
                    var question = new Question
                    {
                        Text = questiondto.QuestionText,
                        SurveyId = questiondto.SurveyId,
                    };
                    var options = questiondto.Options;
                    questionRepository.Add(question);
                    foreach (var option in options)
                    {
                        var newoption = new Option
                        {
                            Text = option.OptionText,
                            QuestionId = question.Id,
                        };
                        optionRepository.Add(newoption);
                    }
                    return question.Id;
                }
                else
                    throw new Exception("survey id not found");
            }
        }
        public List<ShowListQuestionDto> GetListQuestions(int surveyid)
        {
            var question = questionRepository.GetList(surveyid);
            if (question.Count() > 0)
            {
                return question;
            }
            else
                throw new Exception("list not exist");
        }
        public bool CorrectQuestionOption(int questionid, int optionid, int surveyid)
        {
            return questionRepository.CorrectQuestionOption(questionid, optionid, surveyid);
        }
        public List<ListAllQuestionDto> GetAllQuestion()
        {
            var questions= questionRepository.GetAllQuestion();
            if (questions.Count() > 0)
            {
                return questions;
            }
            else
                throw new Exception("list not exist");
        }
    }
}
