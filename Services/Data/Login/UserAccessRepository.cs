using Almacen_Sistema.Services.Security;
using System.Windows;

namespace Almacen_Sistema.Services.Data.Login;

public class UserAccessRepository : IUserAccessRepository
{
    public int IdUserAuthenticated { get; private set; }
    public Task<bool> AuthenticateUser(string username,string password)
    {
        IdUserAuthenticated=0;
        try { IdUserAuthenticated=new AccountSecurityService().Authenticate(username,password); }
        catch(Exception ex) { MessageBox.Show("No se pudo verificar el acceso: "+ex.Message); }
        return Task.FromResult(IdUserAuthenticated>0);
    }
}
