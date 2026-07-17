using BookMyDoctor.Utility.Logger;

namespace BookMyDoctor.Repository.Repositories.RepositoriesBase
{
    public abstract class RepositoryBase : LoggerBase
    {
        protected override string LayerName => "Repository";
    }
}