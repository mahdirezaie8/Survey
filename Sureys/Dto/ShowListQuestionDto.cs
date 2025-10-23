namespace Surveys.Dto
{
    public class ShowListQuestionDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public List<OptionDto> Options { get; set; }
    }
}
