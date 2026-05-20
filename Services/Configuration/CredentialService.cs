using Almacen_Sistema.Composition;
using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Data.AccessUsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Configuration
{
    public class CredentialService : ICredentialService
    {
        public CredentialService()
        {
            _userAccessRepository = new UserAccessRepository();
        }

        private readonly IUserAccessRepository _userAccessRepository;
        
        public async Task<ServiceResult> NewCredentialUserAsync(string username, string password)
        {
            var result = await _userAccessRepository.InsertNewAccessUser(username, password);
            if(result)
                return ServiceResult.Success("Credenciales de usuario creadas correctamente");
            return ServiceResult.Failure("No se pudo crear la credencial de usuario");
        }

        public async Task<ServiceResult> UpdateCredentialUserAsync(UserAccess access)
        {
            var result = await _userAccessRepository.UpdateInformationAccessUser(access);
            if (result)
                return ServiceResult.Success("Informacion de acceso actulizada correctamente");
            return ServiceResult.Failure("No se pudo actulizar la credencial de usuario");
        }

        public async Task<bool> ValidateCredentialUser(string username, int? IdAccessCredential = null)
        {
            var result = await _userAccessRepository.ValidateExistUserNameCredential(username);
            if(IdAccessCredential != null)
            {
                if ((result > 0) && (IdAccessCredential != result))
                    return true;
            }
            else
            {
                if (result > 0)
                    return true;
            }
            return false;
        }
    }
}
