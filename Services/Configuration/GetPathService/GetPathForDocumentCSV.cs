using Almacen_Sistema.Services.Documents.PDFReportService.GetPathService;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.Services.Configuration.GetPathService
{
    public class GetPathForDocumentCSV : IPathSaveService
    {
        public string? GetPdfSavePath(string suggestedFileName)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Guardar archivo CSV",
                FileName = suggestedFileName,
                DefaultExt = ".csv",
                Filter = "Archivo CSV (*.csv)|*.csv",
                AddExtension = true,
                OverwritePrompt = true
            };

            bool? result = saveFileDialog.ShowDialog();

            if (result == true)
            {
                return saveFileDialog.FileName;
            }

            return null;
        }
    }
}
