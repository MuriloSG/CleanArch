
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Domain.Entities;
using System.Data;
using Dapper;

namespace CleanArch.Infrastructure.Repositories.UsersRepositories
{
    public class UserRepositoryDapper : IUserRepositoryDapper
    {
        private IDbConnection _dbConnection;

        public UserRepositoryDapper(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<User> FindByEmail(string email)
        {
            string query = @"
                SELECT * 
                FROM ""Users""
                WHERE ""Email"" = @Email
            ";
            return await _dbConnection.QueryFirstOrDefaultAsync<User>(query, new { Email = email });
        }

        public async Task<User> FindById(Guid id)
        {
            string query = @"
                SELECT *
                FROM ""Users""
                WHERE ""Id"" = @Id
            ";
            return await _dbConnection.QueryFirstOrDefaultAsync<User>(query, new { Id = id });
        }

        public async Task<IEnumerable<User>> GetActiveUsers()
        {
            string query = @"
                SELECT *
                FROM ""Users""
                WHERE ""IsActive"" = true
                ORDER BY ""Id"" ASC
            ";
            return await _dbConnection.QueryAsync<User>(query);
        }
    }
}
