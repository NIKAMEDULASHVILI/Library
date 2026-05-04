using Library.Services.Interfaces.Repositories;
using Microsoft.Data.SqlClient;

namespace Library.Repositories;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(string connectionString)
    {
        SqlConnection connection = new(connectionString);
        return Create(connection);
    }

    public static IUnitOfWork Create(SqlConnection connection) 
        => new UnitOfWork(connection);
}