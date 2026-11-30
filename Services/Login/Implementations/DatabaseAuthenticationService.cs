using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Data.Login;
using Almacen_Sistema.Services.Login.Contracts;

namespace Almacen_Sistema.Services.Login.Implementations;

public class DatabaseAuthenticationService : IAuthenticationService
{
    private readonly IUserAccessRepository userAccessRepository;
    public DatabaseAuthenticationService(IUserAccessRepository repository) => userAccessRepository=repository;
    public async Task<UserAccess> CredentialValidation(string username,string password)
    {
        if(!await userAccessRepository.AuthenticateUser(username,password)) return null!;
        return new UserAccess(userAccessRepository.IdUserAuthenticated,username.Trim(),string.Empty);
    }
}
