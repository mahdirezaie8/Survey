namespace Surveys.Dto
{
    public class QuestionDto
    {
        public string QuestionText { get; set; }
        public int SurveyId { get; set; }
        public List<OptionDto> Options { get; set; }
    }
}
