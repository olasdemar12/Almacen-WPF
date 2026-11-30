using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Movements;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Almacen_Sistema.Services.Home
{
    public class HomeService : IHomeService
    {
        public HomeService()
        {
        }
        public async Task<decimal> GetValueInventory()
        {
            SqliteConnection? connection = null;
            decimal value = 0;
            try
            {
                connection = DatabaseManager.Instance.CreateConnection();
                await connection.OpenAsync();

                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"
SELECT
    COALESCE(SUM(S.TotalAmount * P.PurchasePrice), 0) AS TotalInventoryValue
FROM CurrentStocks AS S
INNER JOIN Products AS P 
    ON S.IdProduct = P.IdProduct;
";
                using SqliteDataReader reader = await command.ExecuteReaderAsync();

                while (reader.Read())
                {
                    value = await reader.IsDBNullAsync(0) ? 0 : reader.GetDecimal(0);
                }

                await reader.CloseAsync();
                return value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ocurio un Error al consultar el valor total del Inventario", MessageBoxButton.OK, MessageBoxImage.Error);
                return value;
            }
            finally
            {
                if (connection != null)
                {

                    await connection.CloseAsync();
                }
            }
        }
    }
}
