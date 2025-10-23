using Surveys.Contact.IRepositories;
using Surveys.Entities;
using Surveys.Infrastructure;

namespace Surveys.Repositories
{
    public class OptionRepository: IOptionRepository
    {
        AppDbContext _appDbContext=new AppDbContext();
        public void Add(Option option)
        {
            _appDbContext.options.Add(option);
            _appDbContext.SaveChanges();
        }
    }
}
