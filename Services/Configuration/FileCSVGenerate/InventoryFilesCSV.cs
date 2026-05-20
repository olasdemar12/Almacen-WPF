using Almacen_Sistema.Services.Inventory;
using Almacen_Sistema.Services.Movements.Contracts.Panels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Almacen_Sistema.Services.Configuration.FileCSVGenerate
{
    public class InventoryFilesCSV : ICreateFileCSV
    {

        public InventoryFilesCSV()
        {
            _inventoryService = new InventoryService();
        }

        private readonly IInventoryService _inventoryService;

        public async Task<bool> GenerateFileAsync(string path, string filename)
        {
            if (await _inventoryService.GetInventoryRows() == null)
            {
                MessageBox.Show($"No hay datos para generar el archivo {filename}");
                return false;
            }

            await GenerateStocksFile(path);
            return true;
        }

        private async Task GenerateStocksFile(string path)
        {
            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(path, false, encoding);
            await writer.WriteLineAsync("IdStock,IdProduct,TotalAmount,MiniumStock");

            var listStocks = await _inventoryService.GetInventoryRows();
            if(listStocks != null)
            {
                foreach (var stocks in listStocks)
                {
                    string line = string.Join(",", new string[]
                    {
                    EscapeCsv(stocks.IdStock.ToString()),
                    EscapeCsv(stocks.IdProduct.ToString()),
                    EscapeCsv(stocks.TotalStock.ToString()),
                    EscapeCsv(stocks.MiniumStock.ToString())
                    });
                    await writer.WriteLineAsync(line);
                }
            }
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            bool mustUseQuotes =
                value.Contains(",") ||
                value.Contains("\"") ||
                value.Contains("\n") ||
                value.Contains("\r");

            value = value.Replace("\"", "\"\"");

            if (mustUseQuotes)
                return $"\"{value}\"";

            return value;
        }
    }
}
