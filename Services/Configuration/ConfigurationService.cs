using Almacen_Sistema.Composition;
using Almacen_Sistema.Services.Configuration.FileCSVGenerate;
using Almacen_Sistema.Services.Configuration.GetPathService;
using Almacen_Sistema.Services.Documents.PDFReportService.GetPathService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Configuration
{
    public class ConfigurationService : IConfigurationService
    {
        public ConfigurationService()
        {
            _pathSaveService = new GetPathForDocumentCSV();
        }

        private readonly IPathSaveService _pathSaveService;
        private ICreateFileCSV _createFileCSV;

        public async Task<ServiceResult> SaveDocumentAsync(DocumentCSVModuleGenerate module)
        {
            var nameFile = $"{module} - {DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}";
            var path = _pathSaveService.GetPdfSavePath(nameFile);
            if(path != null)
            {
                switch (module)
                {
                    case DocumentCSVModuleGenerate.Productos:
                        _createFileCSV = new ProductsFilesCSV();
                        var resultFile1 = await _createFileCSV.GenerateFileAsync(path, nameFile);
                        if (resultFile1)
                            return ServiceResult.Success($"Archivo del modulo {module} creado correctamente");
                        break;
                    case DocumentCSVModuleGenerate.Movimientos:
                        _createFileCSV = new MovementsFilesCSV();
                        var resultFile2 = await _createFileCSV.GenerateFileAsync(path, nameFile);
                        if (resultFile2)
                            return ServiceResult.Success($"Archivo del modulo {module} creado correctamente");
                        break;
                    case DocumentCSVModuleGenerate.Invetario:
                        _createFileCSV = new InventoryFilesCSV();
                        var resultFile3 = await _createFileCSV.GenerateFileAsync(path, nameFile);
                        if (resultFile3)
                            return ServiceResult.Success($"Archivo del modulo {module} creado correctamente");
                        break;
                }
            }
            return ServiceResult.Failure("No se pudo generar el archivo solicitado");
        }
    }
}
