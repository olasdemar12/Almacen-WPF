using Almacen_Sistema.MVVM.Models.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Data.AccessUsers
{
    public interface IUserAccessRepository
    {
        public Task<bool> UpdateInformationAccessUser(UserAccess access);
        public Task<bool> InsertNewAccessUser(string user, string password);
        public Task<int> ValidateExistUserNameCredential(string username);
    }
}
