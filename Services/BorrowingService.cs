using LibraryAPI.Models;
using LibraryAPI.Data;
using Dapper;
using System.Data;

namespace LibraryAPI.Services
{
    public class BorrowingService
    {
        private readonly ApplicationDbContext _context;

        public BorrowingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<dynamic>> GetAllBorrowings()
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                SELECT b.*, books.title as BookTitle, members.full_name as MemberName 
                FROM borrowings b
                JOIN books ON b.book_id = books.id
                JOIN members ON b.member_id = members.id
                ORDER BY b.borrow_date DESC";

            return await connection.QueryAsync(sql);
        }

        public async Task<dynamic?> GetBorrowingById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                SELECT b.*, books.title as BookTitle, members.full_name as MemberName 
                FROM borrowings b
                JOIN books ON b.book_id = books.id
                JOIN members ON b.member_id = members.id
                WHERE b.id = @Id";

            return await connection.QueryFirstOrDefaultAsync(sql, new { Id = id });
        }

        public async Task<int> CreateBorrowing(Borrowing borrowing)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var sql = @"
                    INSERT INTO borrowings (book_id, member_id, borrow_date, due_date, status) 
                    VALUES (@BookId, @MemberId, @BorrowDate, @DueDate, 'borrowed');
                    SELECT LAST_INSERT_ID();";

                var id = await connection.ExecuteScalarAsync<int>(sql, borrowing, transaction);

                await connection.ExecuteAsync(
                    "UPDATE books SET available_stock = available_stock - 1 WHERE id = @BookId",
                    new { borrowing.BookId }, transaction);

                transaction.Commit();
                return id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> ReturnBook(int id, DateTime returnDate, decimal fineAmount = 0)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var borrowing = await connection.QueryFirstOrDefaultAsync<Borrowing>(
                    "SELECT book_id FROM borrowings WHERE id = @Id",
                    new { Id = id }, transaction);

                if (borrowing == null) return false;

                await connection.ExecuteAsync(
                    @"UPDATE borrowings SET return_date = @ReturnDate, status = 'returned', fine_amount = @FineAmount 
                      WHERE id = @Id",
                    new { ReturnDate = returnDate, FineAmount = fineAmount, Id = id }, transaction);

                await connection.ExecuteAsync(
                    "UPDATE books SET available_stock = available_stock + 1 WHERE id = @BookId",
                    new { borrowing.BookId }, transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}