using BookifyAPI.Models;

namespace BookifyAPI.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
        void Delete(Book book);
        Task<bool> SaveChangesAsync();
    }
}
