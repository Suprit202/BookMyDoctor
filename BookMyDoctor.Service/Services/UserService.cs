using AutoMapper;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Service.Services.ServicesBase;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.Services.IServices;

public class UserService : ServiceBase, IUserService
{
    private readonly IUserRepository _repo;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<UserDTO>> GetAllUsers()
    {
        try
        {
            var users = await _repo.GetAllAsync();

            return _mapper.Map<List<UserDTO>>(users);
        }
        catch (Exception error)
        {
            HandleError(error);
            throw;
        }
    }
}