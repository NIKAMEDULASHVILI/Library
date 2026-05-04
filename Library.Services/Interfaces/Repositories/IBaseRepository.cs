namespace Library.Services.Interfaces.Repositories;

public interface IBaseRepository<T> where T : class
{
    T? GetById(object id);
    IEnumerable<T> Search(string text);
    int Insert(T entity);
    void Update(T entity);
    void Delete(object id);
}
