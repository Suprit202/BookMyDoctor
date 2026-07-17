using BookMyDoctor.Repositories.Repository;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.Service.Services.ServicesBase;
using System;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services
{
    public class InitializationService : ServiceBase, IInitializationService
    {
        private readonly IInitializationRepository _repository;

        public InitializationService(IInitializationRepository repository)
        {
            _repository = repository;
        }

        public async Task InitializeDatabaseAsync()
        {
            try
            {
                await _repository.ResetAndSeedDatabaseAsync();
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }
    }
}