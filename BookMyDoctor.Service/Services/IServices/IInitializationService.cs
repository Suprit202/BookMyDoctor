using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.Services.IServices
{
    public interface IInitializationService
    {
        Task InitializeDatabaseAsync();
    }
}
