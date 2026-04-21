using LibraryAPI.Models;
using LibraryAPI.Data;
using Dapper;

namespace LibraryAPI.Services
{
    public class MemberService
    {
        private readonly ApplicationDbContext _context;

        public MemberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembers()
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM members ORDER BY id DESC";
            return await connection.QueryAsync<Member>(sql);
        }

        public async Task<Member?> GetMemberById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM members WHERE id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Id = id });
        }

        public async Task<Member?> GetMemberByEmail(string email)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM members WHERE email = @Email";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Email = email });
        }

        public async Task<int> CreateMember(Member member)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                INSERT INTO members (member_number, full_name, email, phone, address) 
                VALUES (@MemberNumber, @FullName, @Email, @Phone, @Address);
                SELECT LAST_INSERT_ID();";

            return await connection.ExecuteScalarAsync<int>(sql, member);
        }

        public async Task<bool> UpdateMember(int id, Member member)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                UPDATE members 
                SET full_name = @FullName, email = @Email, phone = @Phone, 
                    address = @Address, is_active = @IsActive
                WHERE id = @Id";

            var affected = await connection.ExecuteAsync(sql, new
            {
                member.FullName,
                member.Email,
                member.Phone,
                member.Address,
                member.IsActive,
                Id = id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteMember(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "DELETE FROM members WHERE id = @Id";
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}