using BookMyDoctor.Service.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BookMyDoctor.Controllers
{
    [Route("Admin")]
    public class InitController : Controller
    {
        private readonly IInitializationService _initService;

        public InitController(IInitializationService initService)
        {
            _initService = initService;
        }

        [HttpGet("Initialize")]
        public async Task<IActionResult> Initialize()
        {
            try
            {
                await _initService.InitializeDatabaseAsync();

                return Content("Database successfully initialized! \n\n" +
                               "- Transactional data wiped (Appointments, Leaves, Mappings).\n" +
                               "- Lookups verified.\n" +
                               "- 3 Hospitals verified.\n" +
                               "- 1 System Admin verified.\n" +
                               "- 5 Doctors seeded with varied schedules and mapped to hospitals/departments.");
            }
            catch (Exception ex)
            {
                return Content($@"
                    ERROR INITIALIZING DATABASE: {ex.Message} 
                    
                    INNER EXCEPTION: {ex.InnerException?.Message}
                    
                    STACK TRACE: 
                    {ex.StackTrace}
                ");
            }
        }
    }
}