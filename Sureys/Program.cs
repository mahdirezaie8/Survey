using Surveys.Contact.IServices;
using Surveys.Dto;
using Surveys.Entities;
using Surveys.Extension;
using Surveys.Services;

IUserService userService = new UserService();
ISurveyService surveyService = new SurveyService();
IQuestionService questionService = new QuestionService();
IVoteService voteService = new VoteService();
UserDto user = null;
while (true)
{
    do
    {
        Console.Clear();
        Console.WriteLine("0.Exit");
        Console.WriteLine("1.Login");
        Console.Write("which one ?");
        string input = Console.ReadLine();
        int? number = int.TryParse(input, out int temp) ? temp : (int?)null;
        switch (number)
        {
            case 0:
                Environment.Exit(0);
                break;
            case 1:
                Console.Clear();
                Console.WriteLine("enter username");
                string username = Console.ReadLine();
                Console.WriteLine("enter password");
                string password = Console.ReadLine();
                try
                {
                    user = userService.Login(username, password);
                    Console.WriteLine("login was successful");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            default:
                Console.Clear();
                Console.WriteLine("please enter true number");
                Console.ReadKey();
                break;
        }
    }
    while (user == null);
    if (user.Role is Surveys.enums.RoleEnum.Admin)
    {
        Admin();
    }
    if (user.Role is Surveys.enums.RoleEnum.NormalUser)
    {
        NormalUser();
    }
}
void Admin()
{
    int? number = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("0.exit");
        Console.WriteLine("1.create survey");
        Console.WriteLine("2.create question");
        Console.WriteLine("3.Delete survey");
        Console.WriteLine("4.show vote total and user ");
        Console.WriteLine("5.show vote count and percentage");
        string input = Console.ReadLine();
        number = int.TryParse(input, out int temp) ? temp : (int?)null;
        switch (number)
        {
            case 0:
                break;
            case 1:
                Console.Clear();
                Console.WriteLine("enter title");
                string title = Console.ReadLine();
                var survaydto = new SurveyDto()
                {
                    CreatedByUserId = user.Id,
                    Title = title
                };
                try
                {
                    int surveyid = surveyService.CreateServey(survaydto);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            case 2:
                Console.Clear();
                Console.WriteLine("enter SurveyId");
                int Surveyid = int.Parse(Console.ReadLine());
                Console.WriteLine("enter question text");
                string questiontext = Console.ReadLine();
                List<OptionDto> options = new List<OptionDto>();
                for (int i = 1; i < 5; i++)
                {
                    Console.WriteLine($"enter option {i}");
                    string option = Console.ReadLine();
                    OptionDto newOption = new OptionDto
                    {
                        OptionText = option
                    };

                    options.Add(newOption);

                }
                var question = new QuestionDto
                {
                    SurveyId = Surveyid,
                    QuestionText = questiontext,
                    Options = options
                };
                try
                {
                    questionService.CreateQuestion(question);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            case 3:
                try
                {
                    var listsurvey = surveyService.GetListSurvey();
                    ConsolePainter.WriteTable(listsurvey);
                    Console.WriteLine("enter survey id:");
                    int surveyid = int.Parse(Console.ReadLine());
                    surveyService.DeleteSurvey(surveyid);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            case 4:
                Console.Clear();
                try
                {
                    Console.WriteLine("enter survey id:");
                    int newsurveyid = int.Parse(Console.ReadLine());
                    var listuser = voteService.GetListVoteUser(newsurveyid);
                    int countuser = voteService.GetcountVoteUser(newsurveyid);
                    Console.WriteLine($"total number: {countuser}");
                    ConsolePainter.WriteTable(listuser);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            case 5:
                Console.Clear();
                try
                {
                    var list = questionService.GetAllQuestion();
                    ConsolePainter.WriteTable(list);
                    Console.WriteLine("enter question id:");
                    int questionid = int.Parse(Console.ReadLine());
                    var optionlist = voteService.NumberOfVoteOption(questionid);
                    ConsolePainter.WriteTable(optionlist);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            default:
                Console.Clear();
                Console.WriteLine("please enter true number");
                Console.ReadKey();
                break;
        }
    }
    while (number > 0 || number == null);
}
void NormalUser()
{
    int? number = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("0.exit");
        Console.WriteLine("1.show list");
        string input = Console.ReadLine();
        number = int.TryParse(input, out int temp) ? temp : (int?)null;
        switch (number)
        {
            case 0:
                break;
            case 1:
                Console.Clear();
                try
                {
                    var listsurvey = surveyService.GetListSurvey();
                    ConsolePainter.WriteTable(listsurvey);
                    Console.WriteLine("enter survey id :");
                    int surveyid = int.Parse(Console.ReadLine());
                    Console.Clear();
                    var list = questionService.GetListQuestions(surveyid);
                    foreach (var item in list)
                    {
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine($"question {item.Id} : {item.QuestionText} ?");
                        ConsolePainter.WriteTable(item.Options);
                    }
                    int newnumber = 0;
                    var result = voteService.GetVoteUser(user.Id, surveyid);
                    do
                    {
                        Console.WriteLine("do you want to vote?");
                        Console.Write("1.yes 0.no ?");
                        newnumber = int.Parse(Console.ReadLine());
                        switch (newnumber)
                        {
                            case 0:
                                break;
                            case 1:
                                if (result == false)
                                {
                                    Console.Write("enter question id :");
                                    int questionid = int.Parse(Console.ReadLine());
                                    Console.Write("enter option :");
                                    int option = int.Parse(Console.ReadLine());
                                    bool correct = questionService.CorrectQuestionOption(questionid, option, surveyid);
                                    if (correct)
                                    {
                                        bool newresult = voteService.GetVoteQuestionUser(user.Id, questionid);
                                        if (newresult)
                                        {
                                            Console.WriteLine("you voted on this question");
                                        }
                                        else
                                        {
                                            var votedto = new VoteDto()
                                            {
                                                QuestionId = questionid,
                                                OptionId = option,
                                                UserId = user.Id,
                                            };
                                            int voteid = voteService.CreateVote(votedto, surveyid);
                                        }
                                    }
                                    else
                                        Console.WriteLine("entre true option");
                                }
                                else
                                    Console.WriteLine("you participated in this survey");
                                break;
                        }
                    }
                    while (newnumber > 0 && result == false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
                break;
            default:
                Console.Clear();
                Console.WriteLine("please enter true number");
                Console.ReadKey();
                break;
        }
    }
    while (number > 0 || number == null);
}