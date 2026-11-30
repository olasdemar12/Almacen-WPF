using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Security;

namespace Almacen_Sistema.Services.Data.AccessUsers;

public class UserAccessRepository : IUserAccessRepository
{
    public Task<bool> InsertNewAccessUser(string user,string password)
    {
        try { new AccountSecurityService().CreateAccount(user,password); return Task.FromResult(true); }
        catch { return Task.FromResult(false); }
    }
    // El formulario heredado no verifica la contraseña actual. Deshabilitado por seguridad.
    public Task<bool> UpdateInformationAccessUser(UserAccess access) => Task.FromResult(false);
    public Task<int> ValidateExistUserNameCredential(string username) => Task.FromResult(new AccountSecurityService().FindUserId(username));
}
