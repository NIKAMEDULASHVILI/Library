using Library.DTO.People;
using Library.Services.Interfaces.Repositories;
using Microsoft.Data.SqlClient;

namespace Library.Repositories;

internal sealed class AuthorRepository : BaseRepository<AuthorDto>, IAuthorRepository 
{
    public AuthorRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
