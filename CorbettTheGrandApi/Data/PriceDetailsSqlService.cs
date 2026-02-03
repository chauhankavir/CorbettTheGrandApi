using CorbettTheGrandApi.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CorbettTheGrandApi.Data
{
    public class PriceDetailsSqlService
    {

        private readonly ISqlConnectionFactory<PriceDetailsSqlService> _connectionFactory;

        public PriceDetailsSqlService(ISqlConnectionFactory<PriceDetailsSqlService> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<PriceDetails>> GetPriceDetailsDataAsync()
        {
            var users = new List<PriceDetails>();

            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.GetPriceDetails", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new PriceDetails
                {
                    ID = reader.GetInt32(0),
                    RoomName = reader.GetString(1),
                    RoomPrice = reader.GetDecimal(2),
                    IsActive = reader.GetInt32(3),
                    CreatedBy = reader.GetString(4)
                });
            }

            return users;
        }

        public async Task<int> SavePriceDetailsAsync(PriceDetails priceDetails)
        {
            if (!(priceDetails.ID > 0))
            {
                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.CreatePriceDetails", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@RoomName", SqlDbType.NVarChar, 300).Value = priceDetails.RoomName;
                cmd.Parameters.Add("@RoomPrice", SqlDbType.Decimal, 500).Value = priceDetails.RoomPrice;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = priceDetails.IsActive;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 300).Value = priceDetails.CreatedBy;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
            else
            {
                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.UpdatePriceDetails", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = priceDetails.ID;
                cmd.Parameters.Add("@RoomName", SqlDbType.NVarChar, 300).Value = priceDetails.RoomName;
                cmd.Parameters.Add("@RoomPrice", SqlDbType.NVarChar, 300).Value = priceDetails.RoomPrice;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = priceDetails.IsActive;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 300).Value = priceDetails.CreatedBy;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
        }

        public async Task DeleteRoomAsync(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.DeletePriceDetails", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cmd.ExecuteNonQueryAsync();
        }
    }
}

