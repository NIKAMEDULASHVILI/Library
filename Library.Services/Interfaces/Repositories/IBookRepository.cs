using Library.DTO.Books;

namespace Library.Services.Interfaces.Repositories;

public interface IBookRepository : IBaseRepository<BookDto>
{
    void AssignAuthor(int bookId, int authorId);
    void UnAssignAuthor(int bookId, int authorId);
    IEnumerable<DTO.People.AuthorDto> GetAuthors(int bookId);
}
