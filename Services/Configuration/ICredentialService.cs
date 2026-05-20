using Almacen_Sistema.Composition;
using Almacen_Sistema.MVVM.Models.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Configuration
{
    public interface ICredentialService
    {
        public Task<ServiceResult> UpdateCredentialUserAsync(UserAccess access);
        public Task<ServiceResult> NewCredentialUserAsync(string username, string password);
        public Task<bool> ValidateCredentialUser(string username, int? IdAccessCredential = null);
    }
}
