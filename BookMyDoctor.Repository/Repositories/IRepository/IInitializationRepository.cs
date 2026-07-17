namespace BookMyDoctor.Repositories.Repository
{
    public interface IInitializationRepository
    {
        Task ResetAndSeedDatabaseAsync();
    }
}