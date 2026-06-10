using BookifyAPI.Data;
using BookifyAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookifyAPI.Repositories
{
    public class BookRepository : IBookRepository
    {
            private readonly ApplicationDbContext _context;

            public BookRepository(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Book>> GetAllAsync()
            {
                return await _context.Books.ToListAsync();
            }

            public async Task<Book?> GetByIdAsync(int id)
            {
                return await _context.Books.FindAsync(id);
            }

            public async Task AddAsync(Book book)
            {
                await _context.Books.AddAsync(book);
            }

            public void Update(Book book)
            {
                _context.Books.Update(book);
            }

            public void Delete(Book book)
            {
                _context.Books.Remove(book);
            }

            public async Task<bool> SaveChangesAsync()
            {
                return (await _context.SaveChangesAsync()) > 0;
            }
        }
    }