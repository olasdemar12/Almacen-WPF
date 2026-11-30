using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Home
{
    public interface IHomeService
    {
        public Task<decimal> GetValueInventory();
    }
}
