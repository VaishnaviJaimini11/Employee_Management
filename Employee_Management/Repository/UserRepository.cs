using Dapper;
using Employee_Management.Model;
using Employee_Management.Repository.Interface;
using System.Data;
using System.Data.SqlClient;

namespace Employee_Management.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT UserId, Username, PasswordHash, Email, CreatedDate 
                              FROM Users 
                              WHERE Username = @Username";

                return await connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });
            }
        }

        public async Task<User> CreateUserAsync(User user)
        {
            using (var connection = CreateConnection())
            {
                var query = @"INSERT INTO Users (Username, PasswordHash, Email, CreatedDate)
                              VALUES (@Username, @PasswordHash, @Email, GETDATE());
                              SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    user.Username,
                    user.PasswordHash,
                    user.Email
                };

                var newId = await connection.ExecuteScalarAsync<int>(query, parameters);
                user.UserId = newId;

                return user;
            }
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT COUNT(1) 
                              FROM Users 
                              WHERE Username = @Username";

                var count = await connection.ExecuteScalarAsync<int>(query, new { Username = username });
                return count > 0;
            }
        }
    }
}
