using Almacen_Sistema.Services.Data.Movements.Outputs;
using Almacen_Sistema.Services.Data.Movements.Tickets;
using Almacen_Sistema.Services.Movements.Contracts;
using Almacen_Sistema.Services.Movements.Implementations;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Almacen_Sistema.Services.Configuration.FileCSVGenerate
{
    public class MovementsFilesCSV : ICreateFileCSV
    {
        public MovementsFilesCSV()
        {
            _transactionService = new TransactionService();
            _outputsRepository = new OutputsRepository();
            _ticketsRepository = new TicketsRepository();
        }

        private readonly ITransactionService _transactionService;
        private readonly IOutputsRepository _outputsRepository;
        private readonly ITicketsRepository _ticketsRepository;

        public async Task<bool> GenerateFileAsync(string path, string filename)
        {
            if (await _transactionService.GetAllTransactionAsync() == null)
            {
                MessageBox.Show($"No hay datos para generar el archivo {filename}");
                return false;
            }
            var FileHistoryMovementsTask = GenerateTransactionHistoryFile(path);
            var FileOutputTask = GenerateOutputsFile(path);
            var FileTicketsTask = GenerateTicketsFile(path);
            await Task.WhenAll(FileHistoryMovementsTask, FileOutputTask, FileTicketsTask);
            return true;
        }

        private async Task GenerateTransactionHistoryFile(string path)
        {
            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(path, false, encoding);
            await writer.WriteLineAsync("IdMovement,IdProduct,TypeMovement,Quantity,RegisterDate,Notes,Confirmed");

            foreach (var transaction in await _transactionService.GetAllTransactionAsync())
            {
                string line = string.Join(",", new string[]
                {
                    EscapeCsv(transaction.IdMovement.ToString()),
                    EscapeCsv(transaction.IdProduct.ToString()),
                    EscapeCsv(transaction.TypeMovement.ToString()),
                    EscapeCsv(transaction.Quantity.ToString()),
                    EscapeCsv(transaction.RegisterDate.ToString("dd-MM-yyyy HH:mm:ss")),
                    EscapeCsv(transaction.Notes),
                    EscapeCsv(transaction.Confirmed.ToString()),
                });
                await writer.WriteLineAsync(line);
            }
        }
        private async Task GenerateOutputsFile(string path)
        {
            string? directory = Path.GetDirectoryName(path);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            string pathCategory = Path.Combine(directory, $"{fileNameWithoutExtension}_Salidas.csv");

            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(pathCategory, false, encoding);
            await writer.WriteLineAsync(
                "IdOutput,IdProduct,RegisterDate,AmountWithDrawn,Notes"
            );
            var listOutputs = await _outputsRepository.SelectAllOutputs();
            if(listOutputs != null)
            {
                foreach (var output in listOutputs)
                {
                    string line = string.Join(",", new string[]
                    {
                    EscapeCsv(output.IdOutput.ToString()),
                    EscapeCsv(output.IdProduct.ToString()),
                    EscapeCsv(output.RegisterDate.ToString("dd-MM-yyyy HH:mm:ss")),
                    EscapeCsv(output.AmountWithDrawn.ToString()),
                    EscapeCsv(output.Notes.ToString()),
                    });
                    await writer.WriteLineAsync(line);
                }
            }
        }
        private async Task GenerateTicketsFile(string path)
        {
            string? directory = Path.GetDirectoryName(path);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            string pathCategory = Path.Combine(directory, $"{fileNameWithoutExtension}_Entradas.csv");

            Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using StreamWriter writer = new StreamWriter(pathCategory, false, encoding);
            await writer.WriteLineAsync(
                "IdTickets,IdProduct,RegisterDate,AmountReceived,Notes"
            );
            var listTickets = await _ticketsRepository.SelectAllTickets();
            if (listTickets != null)
            {
                foreach (var tickets in listTickets)
                {
                    string line = string.Join(",", new string[]
                    {
                    EscapeCsv(tickets.IdTicket.ToString()),
                    EscapeCsv(tickets.IdProduct.ToString()),
                    EscapeCsv(tickets.RegisterDate.ToString("dd-MM-yyyy HH:mm:ss")),
                    EscapeCsv(tickets.AmountRegister.ToString()),
                    EscapeCsv(tickets.Notes.ToString()),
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
