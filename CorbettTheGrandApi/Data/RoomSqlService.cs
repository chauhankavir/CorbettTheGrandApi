using Azure.Core;
using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CorbettTheGrandApi.Data
{
    public class RoomSqlService
    {
        private readonly ISqlConnectionFactory<RoomSqlService> _connectionFactory;

        public RoomSqlService(ISqlConnectionFactory<RoomSqlService> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Room>> GetRoomDataAsync()
        {
            var users = new List<Room>();

            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.GetRooms", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;
            

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new Room
                {
                    ID = reader.GetInt32(0),
                    RoomName = reader.GetString(1),
                    RoomDescription = reader.GetString(2),
                    RoomCapacity = reader.GetInt32(3),
                    RoomFacility = reader.GetInt32(4),
                    IsActive = reader.GetInt32(5),
                    CreatedBy = reader.GetString(6)
                });
            }

            return users;
        }

        public async Task<int> SaveRoomAsync(Room room)
        {
            if (!(room.ID > 0))
            {
                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.CreateRoom", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@RoomName", SqlDbType.NVarChar, 300).Value = room.RoomName;
                cmd.Parameters.Add("@RoomDescription", SqlDbType.NVarChar, 500).Value = room.RoomDescription;
                cmd.Parameters.Add("@RoomCapacity", SqlDbType.Int).Value = room.RoomCapacity;
                cmd.Parameters.Add("@RoomFacility", SqlDbType.Int).Value = room.RoomFacility;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = room.IsActive;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 300).Value = room.CreatedBy;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
            else
            {
                using var conn = _connectionFactory.CreateConnection();
                await ((SqlConnection)conn).OpenAsync();

                using var cmd = new SqlCommand("dbo.UpdateRoom", (SqlConnection)conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = room.ID;
                cmd.Parameters.Add("@RoomName", SqlDbType.NVarChar, 300).Value = room.RoomName;
                cmd.Parameters.Add("@RoomDescription", SqlDbType.NVarChar, 300).Value = room.RoomDescription;
                cmd.Parameters.Add("@RoomCapacity", SqlDbType.NVarChar, 300).Value = room.RoomCapacity;
                cmd.Parameters.Add("@RoomFacility", SqlDbType.Int).Value = room.RoomFacility;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = room.IsActive;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 300).Value = room.CreatedBy;

                var newUserId = await cmd.ExecuteScalarAsync() ?? 0;
                return Convert.ToInt32(newUserId);
            }
        }

        public async Task DeleteRoomAsync(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.DeleteRoom", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cmd.ExecuteNonQueryAsync();
        }


    }
}
