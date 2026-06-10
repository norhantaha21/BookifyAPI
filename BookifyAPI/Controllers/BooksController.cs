using BookifyAPI.Dtos;
using BookifyAPI.Models;
using BookifyAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookifyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;

        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        // 1. GET /api/books (عرض جميع الكتب)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookReadDto>>> GetAllBooks()
        {
            var books = await _repository.GetAllAsync();
            var booksDto = books.Select(b => new BookReadDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price
            });

            return Ok(booksDto);
        }

        // 2. GET /api/books/{id} (عرض كتاب بواسطة الـ Id)
        [HttpGet("{id}", Name = "GetBookById")]
        public async Task<ActionResult<BookReadDto>> GetBookById(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Book with Id {id} was not found." });
            }

            var bookDto = new BookReadDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price
            };

            return Ok(bookDto);
        }

        // 3. POST /api/books (إضافة كتاب جديد)
        [HttpPost]
        public async Task<ActionResult<BookReadDto>> CreateBook(BookCreateDto bookCreateDto)
        {

            var bookModel = new Book
            {
                Title = bookCreateDto.Title,
                Author = bookCreateDto.Author,
                Price = bookCreateDto.Price
            };

            await _repository.AddAsync(bookModel);
            await _repository.SaveChangesAsync();

            var bookReadDto = new BookReadDto
            {
                Id = bookModel.Id,
                Title = bookModel.Title,
                Author = bookModel.Author,
                Price = bookModel.Price
            };

            return CreatedAtRoute(nameof(GetBookById), new { id = bookReadDto.Id }, bookReadDto);
        }

        // 4. PUT /api/books/{id} (تعديل بيانات كتاب)
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBook(int id, BookCreateDto bookUpdateDto)
        {
            var bookFromRepo = await _repository.GetByIdAsync(id);
            if (bookFromRepo == null)
            {
                return NotFound(new { message = $"Sorry, book with Id {id} was not found for update." });
            }

            bookFromRepo.Title = bookUpdateDto.Title;
            bookFromRepo.Author = bookUpdateDto.Author;
            bookFromRepo.Price = bookUpdateDto.Price;

            await _repository.SaveChangesAsync(); 

            return NoContent();
        }

        // 5. DELETE /api/books/{id} (حذف كتاب)
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            var bookFromRepo = await _repository.GetByIdAsync(id);
            if (bookFromRepo == null)
            {
                return NotFound(new { message = $"Sorry, book with Id {id} was not found for deletion." });
            }

            _repository.Delete(bookFromRepo);
            await _repository.SaveChangesAsync();

            return Ok(new { message = "Book deleted successfully." });
        }
    }
}
