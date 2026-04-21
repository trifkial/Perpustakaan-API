using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Services;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly MemberService _memberService;

        public MembersController(MemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Member>>>> GetMembers()
        {
            try
            {
                var members = await _memberService.GetAllMembers();
                return Ok(new ApiResponse<IEnumerable<Member>>
                {
                    Status = "success",
                    Data = members,
                    Total = members.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch members",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Member>>> GetMember(int id)
        {
            try
            {
                var member = await _memberService.GetMemberById(id);
                if (member == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Member not found"
                    });
                }
                return Ok(new ApiResponse<Member> { Status = "success", Data = member });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to fetch member",
                    Error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Member>>> CreateMember(Member member)
        {
            try
            {
                if (string.IsNullOrEmpty(member.MemberNumber) || string.IsNullOrEmpty(member.FullName))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Member number and full name are required"
                    });
                }

                var existingEmail = await _memberService.GetMemberByEmail(member.Email);
                if (existingEmail != null)
                {
                    return Conflict(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Email already exists"
                    });
                }

                var id = await _memberService.CreateMember(member);
                var newMember = await _memberService.GetMemberById(id);

                return CreatedAtAction(nameof(GetMember), new { id },
                    new ApiResponse<Member>
                    {
                        Status = "success",
                        Message = "Member created successfully",
                        Data = newMember
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to create member",
                    Error = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Member>>> UpdateMember(int id, Member member)
        {
            try
            {
                var existingMember = await _memberService.GetMemberById(id);
                if (existingMember == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Member not found"
                    });
                }

                var updated = await _memberService.UpdateMember(id, member);
                if (!updated)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "No changes made"
                    });
                }

                var updatedMember = await _memberService.GetMemberById(id);
                return Ok(new ApiResponse<Member>
                {
                    Status = "success",
                    Message = "Member updated successfully",
                    Data = updatedMember
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to update member",
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteMember(int id)
        {
            try
            {
                var member = await _memberService.GetMemberById(id);
                if (member == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = "error",
                        Message = "Member not found"
                    });
                }

                await _memberService.DeleteMember(id);
                return Ok(new ApiResponse<object>
                {
                    Status = "success",
                    Message = "Member deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = "error",
                    Message = "Failed to delete member",
                    Error = ex.Message
                });
            }
        }
    }
}