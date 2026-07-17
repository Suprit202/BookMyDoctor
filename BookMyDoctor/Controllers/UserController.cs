using AutoMapper;
using BookMyDoctor.Models;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.UI.Controllers.ControllerBase;
using Microsoft.AspNetCore.Mvc;

namespace BookMyDoctor.Controllers
{
    public class UserController : AppControllerBase
    {
        private readonly IUserService _service;
        private readonly IMapper _mapper;

        public UserController(IUserService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dto = await _service.GetAllUsers();

                var vm = _mapper.Map<List<UserViewModel>>(dto);

                return View(vm);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

    }
}
