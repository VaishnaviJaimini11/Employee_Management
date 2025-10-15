using Dapper;
using Employee_Management.Model;
using Employee_Management.Repository.Interface;
using System.Data;
using System.Data.SqlClient;

namespace Employee_Management.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT EmployeeId, FirstName, LastName, Email, PhoneNumber, 
                                     Department, Position, Salary, HireDate, IsActive, 
                                     CreatedDate, UpdatedDate 
                              FROM Employees 
                              WHERE IsActive = 1 
                              ORDER BY EmployeeId DESC";

                return await connection.QueryAsync<Employee>(query);
            }
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT EmployeeId, FirstName, LastName, Email, PhoneNumber, 
                                     Department, Position, Salary, HireDate, IsActive, 
                                     CreatedDate, UpdatedDate 
                              FROM Employees 
                              WHERE EmployeeId = @EmployeeId AND IsActive = 1";

                return await connection.QueryFirstOrDefaultAsync<Employee>(query, new { EmployeeId = id });
            }
        }

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            using (var connection = CreateConnection())
            {
                var query = @"INSERT INTO Employees (FirstName, LastName, Email, PhoneNumber, 
                                                     Department, Position, Salary, HireDate, 
                                                     IsActive, CreatedDate, UpdatedDate)
                              VALUES (@FirstName, @LastName, @Email, @PhoneNumber, 
                                      @Department, @Position, @Salary, @HireDate, 
                                      @IsActive, GETDATE(), GETDATE());
                              SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    employee.FirstName,
                    employee.LastName,
                    employee.Email,
                    employee.PhoneNumber,
                    employee.Department,
                    employee.Position,
                    employee.Salary,
                    employee.HireDate,
                    employee.IsActive
                };

                var newId = await connection.ExecuteScalarAsync<int>(query, parameters);
                employee.EmployeeId = newId;

                return employee;
            }
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            using (var connection = CreateConnection())
            {
                var query = @"UPDATE Employees 
                              SET FirstName = @FirstName, 
                                  LastName = @LastName, 
                                  Email = @Email, 
                                  PhoneNumber = @PhoneNumber, 
                                  Department = @Department, 
                                  Position = @Position, 
                                  Salary = @Salary, 
                                  HireDate = @HireDate, 
                                  UpdatedDate = GETDATE()
                              WHERE EmployeeId = @EmployeeId AND IsActive = 1";

                var parameters = new
                {
                    employee.EmployeeId,
                    employee.FirstName,
                    employee.LastName,
                    employee.Email,
                    employee.PhoneNumber,
                    employee.Department,
                    employee.Position,
                    employee.Salary,
                    employee.HireDate
                };

                var rowsAffected = await connection.ExecuteAsync(query, parameters);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            using (var connection = CreateConnection())
            {
                // Soft delete
                var query = @"UPDATE Employees 
                              SET IsActive = 0, UpdatedDate = GETDATE() 
                              WHERE EmployeeId = @EmployeeId";

                var rowsAffected = await connection.ExecuteAsync(query, new { EmployeeId = id });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> EmployeeExistsAsync(int id)
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT COUNT(1) 
                              FROM Employees 
                              WHERE EmployeeId = @EmployeeId AND IsActive = 1";

                var count = await connection.ExecuteScalarAsync<int>(query, new { EmployeeId = id });
                return count > 0;
            }
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null)
        {
            using (var connection = CreateConnection())
            {
                var query = @"SELECT COUNT(1) 
                              FROM Employees 
                              WHERE Email = @Email AND IsActive = 1";

                object parameters;

                if (excludeEmployeeId.HasValue)
                {
                    query += " AND EmployeeId != @ExcludeEmployeeId";
                    parameters = new { Email = email, ExcludeEmployeeId = excludeEmployeeId.Value };
                }
                else
                {
                    parameters = new { Email = email };
                }

                var count = await connection.ExecuteScalarAsync<int>(query, parameters);
                return count > 0;
            }
        }
    }
}
