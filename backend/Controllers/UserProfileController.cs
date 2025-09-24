using ChatCollaborationApi.DTOs;
using ChatCollaborationApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatCollaborationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<UserProfileController> _logger;

        public UserProfileController(IUserService userService, IFileUploadService fileUploadService, ILogger<UserProfileController> logger)
        {
            _userService = userService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        /// <summary>
        /// Get user profile by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserProfile(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Bio = user.Bio,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile for ID: {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while fetching user profile" });
            }
        }

        /// <summary>
        /// Update current user's profile
        /// </summary>
        [HttpPut]
        public async Task<ActionResult<UserDto>> UpdateProfile(UpdateUserProfileDto updateDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var user = await _userService.UpdateUserProfileAsync(userId, updateDto);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Bio = user.Bio,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                _logger.LogInformation("User profile updated successfully for user: {UserId}", userId);
                return Ok(userDto);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Profile update failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, new { message = "An error occurred while updating profile" });
            }
        }

        /// <summary>
        /// Change user password
        /// </summary>
        [HttpPut("change-password")]
        public async Task<ActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _userService.ChangePasswordAsync(userId, changePasswordDto);

                if (!success)
                {
                    return BadRequest(new { message = "Current password is incorrect" });
                }

                _logger.LogInformation("Password changed successfully for user: {UserId}", userId);
                return Ok(new { message = "Password changed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                return StatusCode(500, new { message = "An error occurred while changing password" });
            }
        }

        /// <summary>
        /// Upload profile picture
        /// </summary>
        [HttpPost("upload-picture")]
        public async Task<ActionResult<UserDto>> UploadProfilePicture([FromForm] ProfilePictureUploadDto uploadDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (!_fileUploadService.IsValidImageFile(uploadDto.ProfilePicture))
                {
                    return BadRequest(new { message = "Invalid file format or size. Please upload a valid image (JPG, PNG, GIF) under 5MB." });
                }

                // Get current user to check for existing profile picture
                var currentUser = await _userService.GetUserByIdAsync(userId);
                if (currentUser == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                // Delete old profile picture if exists
                if (!string.IsNullOrEmpty(currentUser.ProfilePictureUrl))
                {
                    await _fileUploadService.DeleteFileAsync(currentUser.ProfilePictureUrl);
                }

                // Upload new profile picture
                var profilePictureUrl = await _fileUploadService.UploadProfilePictureAsync(uploadDto.ProfilePicture, userId.ToString());

                // Update user profile
                var user = await _userService.UpdateProfilePictureAsync(userId, profilePictureUrl);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Bio = user.Bio,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                _logger.LogInformation("Profile picture uploaded successfully for user: {UserId}", userId);
                return Ok(userDto);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Profile picture upload failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading profile picture");
                return StatusCode(500, new { message = "An error occurred while uploading profile picture" });
            }
        }

        /// <summary>
        /// Delete profile picture
        /// </summary>
        [HttpDelete("delete-picture")]
        public async Task<ActionResult<UserDto>> DeleteProfilePicture()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                
                // Get current user
                var currentUser = await _userService.GetUserByIdAsync(userId);
                if (currentUser == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                // Delete existing profile picture file
                if (!string.IsNullOrEmpty(currentUser.ProfilePictureUrl))
                {
                    await _fileUploadService.DeleteFileAsync(currentUser.ProfilePictureUrl);
                }

                // Update user profile to remove picture URL
                var user = await _userService.UpdateProfilePictureAsync(userId, null!);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Bio = user.Bio,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                _logger.LogInformation("Profile picture deleted successfully for user: {UserId}", userId);
                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting profile picture");
                return StatusCode(500, new { message = "An error occurred while deleting profile picture" });
            }
        }

        /// <summary>
        /// Search users by username (for future chat functionality)
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserDto>>> SearchUsers([FromQuery] string query, [FromQuery] int limit = 10)
        {
            try
            {
                // This is a placeholder implementation for user search
                // In a real application, you would implement proper search functionality
                
                if (string.IsNullOrWhiteSpace(query) || query.Length < 3)
                {
                    return BadRequest(new { message = "Search query must be at least 3 characters long" });
                }

                // For now, return empty list as this is just the basic user authentication and profile setup
                var users = new List<UserDto>();
                
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users");
                return StatusCode(500, new { message = "An error occurred while searching users" });
            }
        }
    }
}