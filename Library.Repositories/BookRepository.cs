using Library.DTO.Books;
using Library.DTO.People;
using Microsoft.Data.SqlClient;
using System.Data;
using Library.Services.Interfaces.Repositories;

namespace Library.Repositories;

internal sealed class BookRepository : BaseRepository<BookDto>, IBookRepository
{
    public BookRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }

    public void AssignAuthor(int bookId, int authorId)
    {
        using SqlCommand cmd = _connection.CreateCommand();
        cmd.CommandText = "usp_AssignAuthor";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@AuthorID", authorId);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public void UnAssignAuthor(int bookId, int authorId)
    {
        using SqlCommand cmd = _connection.CreateCommand();
        cmd.CommandText = "usp_UnassignAuthor";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@AuthorID", authorId);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<AuthorDto> GetAuthors(int bookId)
    {
        using SqlCommand cmd = _connection.CreateCommand();
        cmd.CommandText = "usp_GetAuthorsForBook";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);

        _connection.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new AuthorDto
            {
                AuthorID = (int)reader["AuthorID"],
                FirstName = reader["FirstName"].ToString()!,
                LastName = reader["LastName"] as string,
                Gender = Convert.ToChar(reader["Gender"]),
                BirthDate = reader["BirthDate"] as DateTime?,
                NationalityID = reader["NationalityID"] as int?,
                CityID = reader["CityID"] as int?,
                Biography = reader["Biography"] as string,
                Comment = reader["Comment"] as string,
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }

    public void AssignGenreToBook(int bookId, int genreId)
    {
        using SqlCommand cmd = _connection.CreateCommand();
        cmd.CommandText = "usp_AssignGenre";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@GenreID", genreId);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public void UnassignGenreFromBook(int bookId, int genreId)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_UnassignGenre";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@GenreID", genreId);

        _connection.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<GenreDto> GetGenresForBook(int bookId)
    {
        using SqlCommand cmd = _connection.CreateCommand();

        cmd.CommandText = "usp_GetGenresForBook";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);

        _connection.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new GenreDto
            {
                GenreID = (int)reader["GenreID"],
                Name = (string)reader["Name"].ToString()!,
                ParentID = reader["ParentID"] as int?,
                Description = reader["Description"].ToString()!,
                IsForKids = (bool)reader["IsForKids"],
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }
}
