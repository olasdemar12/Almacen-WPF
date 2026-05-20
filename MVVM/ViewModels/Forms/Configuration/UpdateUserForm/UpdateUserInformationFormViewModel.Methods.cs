using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Forms.Configuration.UpdateUserForm
{
    public partial class UpdateUserInformationFormViewModel
    {
        public static ValidationResult ValidarErroresExternos(string valor, ValidationContext contexto)
        {
            var vm = (UpdateUserInformationFormViewModel)contexto.ObjectInstance;

            if (!string.IsNullOrEmpty(vm._errorMessajeValidation))
            {
                SystemSounds.Hand.Play();
                return new ValidationResult(vm._errorMessajeValidation);
            }
            return ValidationResult.Success;
        }
    }
}
