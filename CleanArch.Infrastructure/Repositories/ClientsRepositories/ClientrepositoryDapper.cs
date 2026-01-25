using CleanArch.Domain.Entities;
using System.Data;
using Dapper;
using CleanArch.Domain.Abstractions.Clients;

namespace CleanArch.Infrastructure.Repositories.ClientsRepositories
{
    public class ClientrepositoryDapper : IClientrepositoryDapper
    {
        private readonly IDbConnection _dbConnection;
        public ClientrepositoryDapper(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        } 

        public async Task<IEnumerable<Client>> GetAllClients()
        {
            string query = @"
                SELECT ""Id"", ""Name"", ""Email"", ""Phone"", ""IsActive""
                FROM ""Clients""
                WHERE ""IsActive"" = true
                ORDER BY ""Id"" ASC;
            ";

            return await _dbConnection.QueryAsync<Client>(query);
        }

        public async Task<Client> GetClientById(Guid id)
        {
            string query = @"
                SELECT *
                FROM ""Clients""
                WHERE ""Id"" = @Id;
            ";
            return await _dbConnection.QueryFirstOrDefaultAsync<Client>(query, new { Id = id });
        }
    }
}
