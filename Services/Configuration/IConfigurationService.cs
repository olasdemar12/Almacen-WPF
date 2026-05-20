using Almacen_Sistema.Composition;
using Almacen_Sistema.Services.Documents.PDFReportService.GetPathService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Configuration
{
    public enum DocumentCSVModuleGenerate
    {
        Productos,
        Movimientos,
        Invetario
    }
    public interface IConfigurationService
    {
        public Task<ServiceResult> SaveDocumentAsync(DocumentCSVModuleGenerate module);
    }

    public interface ICreateFileCSV
    {
        public Task<bool> GenerateFileAsync(string path, string filename);
    }
}
