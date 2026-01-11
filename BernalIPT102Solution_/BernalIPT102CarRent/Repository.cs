using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using BernallPT102CarRent.interfaces;

namespace BernallPT102CarRent
{
    public class Repository : IRepository<Car>
    {
        private readonly string _connectionString;

        public Repository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            const string sql = "SELECT * FROM Cars";

            using var connection = CreateConnection();
            return await connection.QueryAsync<Car>(sql);
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Cars WHERE Id = @Id";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Car>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Car car)
        {
            const string sql = @"
                INSERT INTO Cars (Brand, Model, PricePerDay, IsAvailable)
                VALUES (@Brand, @Model, @PricePerDay, @IsAvailable);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sql, car);
        }

        public async Task<bool> UpdateAsync(Car car)
        {
            const string sql = @"
                UPDATE Cars
                SET Brand = @Brand,
                    Model = @Model,
                    PricePerDay = @PricePerDay,
                    IsAvailable = @IsAvailable
                WHERE Id = @Id
            ";

            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, car) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "DELETE FROM Cars WHERE Id = @Id";

            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        Task<Car?> IRepository<Car>.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}

