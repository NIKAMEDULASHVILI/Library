using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Services.Interfaces.Repositories;

namespace Library.Repositories;

internal sealed class NationalityRepository : BaseRepository<NationalityDto>, INationalityRepository
{
    public NationalityRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
