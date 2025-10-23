using Core.Entities.AdminDashboard;
using Core.Entities.EcomAdmin;
using Core.Interfaces.EcomAdmin;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infrastructure.Repositories.EcomAdminRepository
{
    public class EcomAdminRepository : IEcomAdminRepository
    {
        private readonly string _connectionString;

        public EcomAdminRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<EcomAdminPromotionalContent>> GetEcomAdminPromotionalContentsAsync(string DisplayLocation)
        {
            using var con = new SqlConnection(_connectionString);
            try
            {
                await con.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@DisplayLocation", DisplayLocation, DbType.AnsiString, ParameterDirection.Input, 255);

                var content = await con.QueryAsync<EcomAdminPromotionalContent>(
                    "GetEcomAdminPromotionalContentsByLocation",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return content;
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; 
            }
            finally
            {
                await con.CloseAsync();
            }

        }

    }
}