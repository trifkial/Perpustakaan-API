using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Services;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Book>>>> GetBooks(
            [FromQuery] string? title,
            [FromQuery] string? author)
        {
            try
            {
                var books = await _bookService.GetAllBooks(title, author);
                return Ok(new ApiResponse<IEnumerable<Book>>
                {
                    Status = "success",
                    Data = books,
                    Total = books.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch books",
                    Error = ex.Message
                });
            }
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Book>>> GetBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookById(id);
                if (book == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Book not found"
                    });
                }
                return Ok(new ApiResponse<Book> { Status = "success", Data = book });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch book",
                    Error = ex.Message
                });
            }
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Book>>> CreateBook(Book book)
        {
            try
            {
                if (string.IsNullOrEmpty(book.Title) || string.IsNullOrEmpty(book.Author))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Title and Author are required"
                    });
                }

                var id = await _bookService.CreateBook(book);
                var newBook = await _bookService.GetBookById(id);

                return CreatedAtAction(nameof(GetBook), new { id },
                    new ApiResponse<Book>
                    {
                        Status = "success",
                        Message = "Book created successfully",
                        Data = newBook
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to create book",
                    Error = ex.Message
                });
            }
        }

        // PUT: api/books/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Book>>> UpdateBook(int id, Book book)
        {
            try
            {
                var existingBook = await _bookService.GetBookById(id);
                if (existingBook == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Book not found"
                    });
                }

                var updated = await _bookService.UpdateBook(id, book);
                if (!updated)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "No changes made"
                    });
                }

                var updatedBook = await _bookService.GetBookById(id);
                return Ok(new ApiResponse<Book>
                {
                    Status = "success",
                    Message = "Book updated successfully",
                    Data = updatedBook
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to update book",
                    Error = ex.Message
                });
            }
        }

        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookById(id);
                if (book == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Book not found"
                    });
                }

                await _bookService.DeleteBook(id);
                return Ok(new ApiResponse<object>
                {
                    Status = "success",
                    Message = "Book deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to delete book",
                    Error = ex.Message
                });
            }
        }
    }
}