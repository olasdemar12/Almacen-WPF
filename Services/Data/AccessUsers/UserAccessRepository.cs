using Almacen_Sistema.BaseDirectory;
using Almacen_Sistema.MVVM.Models.Login;
using Almacen_Sistema.Services.Data.ProductDate;
using Microsoft.Data.Sqlite;
using MVVM.Models.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Almacen_Sistema.Services.Data.AccessUsers
{
    public class UserAccessRepository : IUserAccessRepository
    {
        public async Task<bool> InsertNewAccessUser(string user, string password)
        {
            SqliteConnection connection = null;
            try
            {
                connection = DatabaseManager.Instance.CreateConnection();
                await connection.OpenAsync();

                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"
INSERT INTO UserAccess 
(UserCredencial, PasswordUser)
VALUES 
($UserCredencial, $PasswordUser);
SELECT last_insert_rowid();
";
                command.Parameters.AddWithValue("$UserCredencial", user);
                command.Parameters.AddWithValue("$PasswordUser", password);

                var IdUserAccess = (long)await command.ExecuteScalarAsync();
                return IdUserAccess > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al intentar crear una nueva credencial de usuario", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;

            }
            finally
            {
                if (connection != null)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<bool> UpdateInformationAccessUser(UserAccess access)
        {
            SqliteConnection connection = null;
            try
            {
                connection = DatabaseManager.Instance.CreateConnection();
                await connection.OpenAsync();

                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"
UPDATE UserAccess
SET 
UserCredencial = $UserCredencial,
PasswordUser = $PasswordUser
WHERE IdUserAccess = $IdUserAccess;
SELECT changes();
";
                command.Parameters.AddWithValue("$UserCredencial", access.NameUser);
                command.Parameters.AddWithValue("$PasswordUser", access.PasswordUser);
                command.Parameters.AddWithValue("$IdUserAccess", access.IdUser);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ocurio un Error al intenar actualizar una credencial de usuario", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            finally
            {
                if (connection != null)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<int> ValidateExistUserNameCredential( string username)
        {
            SqliteConnection connection = null;
            int result = 0;
            try
            {
                connection = DatabaseManager.Instance.CreateConnection();
                await connection.OpenAsync();

                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"SELECT IdUserAccess FROM UserAccess WHERE UserCredencial = $UserCredencial";
                command.Parameters.AddWithValue("$UserCredencial", username);
                using SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result = reader.IsDBNullAsync(0).Result ? 0 : reader.GetInt32(0);
                }
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ocurio un Error al intentar validar la credencial de usuario", MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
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
