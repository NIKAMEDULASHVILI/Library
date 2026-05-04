using Library.DTO.Books;
using Library.DTO.Borrowing;
using Microsoft.Data.SqlClient;
using System.Data;
using Library.Services.Interfaces.Repositories;

namespace Library.Repositories;

internal sealed class BorrowingRepository : BaseRepository<BorrowingDto>, IBorrowingRepository
{
    public BorrowingRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }

    public BorrowingDetailDto? Get(int bookId, int borrowingId)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_GetBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        _connection.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;

        return new BorrowingDetailDto
        {
            BookID = (int)reader["BookID"],
            BorrowingID = (int)reader["BorrowingID"],
            Quantity = (int)reader["Quantity"],
            UnitPrice = (decimal)reader["UnitPrice"]
        };
    }

    public void Insert(BorrowingDetailDto dto)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_InsertBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", dto.BookID);
        cmd.Parameters.AddWithValue("@BorrowingID", dto.BorrowingID);
        cmd.Parameters.AddWithValue("@Quantity", dto.Quantity);
        cmd.Parameters.AddWithValue("@UnitPrice", dto.UnitPrice);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(BorrowingDetailDto dto)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_UpdateBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", dto.BookID);
        cmd.Parameters.AddWithValue("@BorrowingID", dto.BorrowingID);
        cmd.Parameters.AddWithValue("@Quantity", dto.Quantity);
        cmd.Parameters.AddWithValue("@UnitPrice", dto.UnitPrice);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int bookId, int borrowingId)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_DeleteBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<BookDto> GetBooksForBorrowing(int borrowingId)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_GetBooksForBorrowing";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        _connection.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new BookDto
            {
                BookID = (int)reader["BookID"],
                Title = (string)reader["Title"],
                Annotation = reader["Annotation"] as string,
                PublisherID = reader["PublisherID"] as int?,
                ISBN = (string)reader["ISBN"],
                PublishedYear = (int)reader["PublishedYear"],
                Condition = (byte)reader["Condition"],
                Comment = reader["Comment"] as string,
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }
}
