using Almacen_Sistema.Services.Category.Contracts;
using Almacen_Sistema.Services.Category.Implementations;
using Almacen_Sistema.Services.Data.ProductDate;
using Almacen_Sistema.Services.Product.Contracts;
using Almacen_Sistema.Services.Product.Implementations;
using MVVM.Models.Product;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;
using ProductModel = MVVM.Models.Product.Product;

namespace Almacen_Sistema.Services.Configuration.FileCSVGenerate
{
    public interface IProductDocumentCSV
    {
        public List<ProductModel> GetAllProductsAsync();
    }
    public class ProductsFilesCSV : ICreateFileCSV
    {
        public ProductsFilesCSV()
        {
            _productCSV = new ProductRepository();
            _categoryService = new CategoryService();
        }

        private readonly IProductDocumentCSV _productCSV;
        private readonly ICategoryService _categoryService;

        public async Task<bool> GenerateFileAsync(string path, string filename)
        {
            if (_productCSV.GetAllProductsAsync() == null)
            {
                MessageBox.Show($"No hay datos para generar el archivo {filename}");
                return false;
            }
            var FileProductTask = GenerateProductFile(path);
            var FileCategoryTask = GenerateCategorytFile(path);
            await Task.WhenAll(FileProductTask,FileCategoryTask);
            return true;
        }
        private async Task GenerateCategorytFile(string path)
        {
            string? directory = System.IO.Path.GetDirectoryName(path);
            string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(path);
            string pathCategory = System.IO.Path.Combine(directory, $"{fileNameWithoutExtension}_Catgorias.csv");

            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(pathCategory, false, encoding);
            await writer.WriteLineAsync(
                "IdCategory,CategoryName"
            );

            foreach (var category in await _categoryService.GetAllCategorys())
            {
                string line = string.Join(",", new string[]
                {
                    EscapeCsv(category.IdCategoria.ToString()),
                    EscapeCsv(category.NombreCategoria),
                });
                await writer.WriteLineAsync(line);
            }
        }
        private async Task GenerateProductFile(string path)
        {
            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(path, false, encoding);
            await writer.WriteLineAsync(
                "IdProduct,ProductName,BarCode,TypeSale,PurchasePrice,SalePrice,IdCategory,Active"
            );

            foreach (var product in _productCSV.GetAllProductsAsync())
            {
                string line = string.Join(",", new string[]
                {
                    EscapeCsv(product.IdProduct?.ToString() ?? string.Empty),
                    EscapeCsv(product.ProductName),
                    EscapeCsvBarcode(product.BarCode),
                    EscapeCsv(product.SaleType),
                    EscapeCsv(product.PurchasePrice.ToString("0.00", CultureInfo.InvariantCulture)),
                    EscapeCsv(product.SalePrice.ToString("0.00", CultureInfo.InvariantCulture)),
                    EscapeCsv(product.IdCategory.ToString()),
                    EscapeCsv(product.Active.ToString())
                });
                await writer.WriteLineAsync(line);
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

        private static string EscapeCsvBarcode(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Replace("\"", "\"\"");

            return $"=\"{value}\"";
        }
    }
}
