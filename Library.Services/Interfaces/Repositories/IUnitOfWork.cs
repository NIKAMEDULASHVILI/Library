namespace Library.Services.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
    void OpenConnection();
    void CloseConnection();

    IAuthorRepository AuthorRepository { get; }
    IBookRepository BookRepository { get; }
    IGenreRepository GenreRepository { get; }
    ICustomerRepository CustomerRepository { get; }
    ICityRepository CityRepository { get; }
    ICountryRepository CountryRepository { get; }
    INationalityRepository NationalityRepository { get; }
    IPublisherRepository PublisherRepository { get; }
    ISubscriptionRepository SubscriptionRepository { get; }
    IBorrowingRepository BorrowingRepository { get; }
}
