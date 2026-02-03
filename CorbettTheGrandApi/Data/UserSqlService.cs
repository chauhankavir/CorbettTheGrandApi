using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CorbettTheGrandApi.Data
{
    public class UserSqlService
    {
        private readonly ISqlConnectionFactory<UserSqlService> _connectionFactory;

        public UserSqlService(ISqlConnectionFactory<UserSqlService> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<UserData?> GetUserDataAsync(string email)
        {
            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.GetUser", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var result = new UserData
            {
                Email = reader.GetString(0),
                PasswordHash = reader.GetString(1),
                UserName = reader.GetString(2)
            };

            return result;
        }

        public async Task<List<User>> GetUserDataAsync()
        {
            var users = new List<User>();

            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.GetUsers", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;
            

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Email = reader.GetString(3),
                    ContactNumber = reader.GetString(4)
                });
            }

            return users;
        }

        public async Task<int> SaveUserAsync(User user)
        {
            var hasher = new PasswordHasher<object>();
            if (!string.IsNullOrEmpty(user.Password))
            {
                string hashedPassword = hasher.HashPassword(null, user.Password);

                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.CreateUser", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 300).Value = user.FirstName;
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 300).Value = user.LastName;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 300).Value = user.Email;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 500).Value = hashedPassword;
                cmd.Parameters.Add("@ContactNumber", SqlDbType.NVarChar, 100).Value = user.ContactNumber;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
            else 
            {
                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.UpdateUser", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = user.Id;
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 300).Value = user.FirstName;
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 300).Value = user.LastName;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 300).Value = user.Email;
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 100).Value = user.ContactNumber;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.DeleteUser", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
