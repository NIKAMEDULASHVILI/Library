using Microsoft.Data.SqlClient;
using Library.DTO.People;
using Library.Services.Interfaces.Repositories;

namespace Library.Repositories;

internal sealed class CustomerRepository : BaseRepository<CustomerDto>, ICustomerRepository
{
    public CustomerRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
