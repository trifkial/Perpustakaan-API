using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Services;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingsController : ControllerBase
    {
        private readonly BorrowingService _borrowingService;

        public BorrowingsController(BorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetBorrowings()
        {
            try
            {
                var borrowings = await _borrowingService.GetAllBorrowings();
                return Ok(new ApiResponse<IEnumerable<object>>
                {
                    Status = "success",
                    Data = borrowings,
                    Total = borrowings.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch borrowings",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> GetBorrowing(int id)
        {
            try
            {
                var borrowing = await _borrowingService.GetBorrowingById(id);
                if (borrowing == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Borrowing record not found"
                    });
                }
                return Ok(new ApiResponse<object> { Status = "success", Data = borrowing });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch borrowing",
                    Error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> CreateBorrowing(Borrowing borrowing)
        {
            try
            {
                if (borrowing.BookId <= 0 || borrowing.MemberId <= 0)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Book ID and Member ID are required"
                    });
                }

                var id = await _borrowingService.CreateBorrowing(borrowing);
                var newBorrowing = await _borrowingService.GetBorrowingById(id);

                return CreatedAtAction(nameof(GetBorrowing), new { id },
                    new ApiResponse<object>
                    {
                        Status = "success",
                        Message = "Book borrowed successfully",
                        Data = newBorrowing
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to create borrowing",
                    Error = ex.Message
                });
            }
        }

        [HttpPut("{id}/return")]
        public async Task<ActionResult<ApiResponse<object>>> ReturnBook(int id, [FromBody] ReturnRequest request)
        {
            try
            {
                var result = await _borrowingService.ReturnBook(id, request.ReturnDate, request.FineAmount);
                if (!result)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Borrowing record not found"
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Status = "success",
                    Message = "Book returned successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to return book",
                    Error = ex.Message
                });
            }
        }
    }

    public class ReturnRequest
    {
        public DateTime ReturnDate { get; set; }
        public decimal FineAmount { get; set; } = 0;
    }
}