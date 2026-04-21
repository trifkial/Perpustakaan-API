using LibraryAPI.Models;
using LibraryAPI.Data;
using Dapper;
using System.Data;

namespace LibraryAPI.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllBooks(string? title = null, string? author = null)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM books WHERE 1=1";

            if (!string.IsNullOrEmpty(title))
                sql += " AND title LIKE @Title";
            if (!string.IsNullOrEmpty(author))
                sql += " AND author LIKE @Author";

            sql += " ORDER BY id DESC";

            var parameters = new DynamicParameters();
            if (!string.IsNullOrEmpty(title))
                parameters.Add("@Title", $"%{title}%");
            if (!string.IsNullOrEmpty(author))
                parameters.Add("@Author", $"%{author}%");

            return await connection.QueryAsync<Book>(sql, parameters);
        }

        public async Task<Book?> GetBookById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM books WHERE id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
        }

        public async Task<int> CreateBook(Book book)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                INSERT INTO books (title, author, isbn, publisher, year_published, stock, available_stock) 
                VALUES (@Title, @Author, @Isbn, @Publisher, @YearPublished, @Stock, @Stock);
                SELECT LAST_INSERT_ID();";

            return await connection.ExecuteScalarAsync<int>(sql, book);
        }

        public async Task<bool> UpdateBook(int id, Book book)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                UPDATE books 
                SET title = @Title, author = @Author, isbn = @Isbn, 
                    publisher = @Publisher, year_published = @YearPublished, 
                    stock = @Stock, updated_at = NOW()
                WHERE id = @Id";

            var affected = await connection.ExecuteAsync(sql, new
            {
                book.Title,
                book.Author,
                book.Isbn,
                book.Publisher,
                book.YearPublished,
                book.Stock,
                Id = id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteBook(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "DELETE FROM books WHERE id = @Id";
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}
