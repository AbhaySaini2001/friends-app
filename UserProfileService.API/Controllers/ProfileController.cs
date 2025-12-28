using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserProfileService.Application.UserProfiles.Commands;
using UserProfileService.Application.UserProfiles.Queries;

namespace UserProfileService.API.Controllers
{
    /// <summary>
    /// Use this controller to manage user profiles, including creating new profiles, 
    /// retrieving existing profiles by ID, and uploading profile images.
    /// </summary>
    /// <param name="mediator"></param>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Creates a new user profile based on the provided command.
        /// </summary>
        /// <remarks>The user ID is extracted from the current user's claims and assigned to the command. 
        /// Ensure the request includes a valid user context and a properly populated <paramref
        /// name="command"/>.</remarks>
        /// <param name="command">The command containing the details required to create the user profile.</param>
        /// <returns>A <see cref="CreatedAtActionResult"/> indicating the location of the newly created user profile,  or a <see
        /// cref="BadRequestResult"/> if the user ID is missing or invalid.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserProfileCommand command)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            if (string.IsNullOrEmpty(userIdString))
            {
                return BadRequest("User ID is required.");
            }

            command.UserId = Guid.Parse(userIdString);
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        /// <summary>
        /// Retrieves a user profile by its unique identifier.
        /// </summary>
        /// <remarks>This method sends a query to retrieve the user profile associated with the specified
        /// <paramref name="id"/>. If the profile is found, it returns an HTTP 200 OK response with the profile data.
        /// Otherwise, it may return an HTTP 404 Not Found response.</remarks>
        /// <param name="id">The unique identifier of the user profile to retrieve.</param>
        /// <returns>An <see cref="IActionResult"/> containing the user profile if found, or an appropriate HTTP response if not.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) =>
            Ok(await _mediator.Send(new GetUserProfileByIdQuery(id)));

        /// <summary>
        /// Uploads a profile image for the specified user.
        /// </summary>
        /// <remarks>The uploaded file is saved to the "Uploads" directory with a name that combines the
        /// user ID and the original file name. Ensure that the file is a valid image and that the "Uploads" directory
        /// is accessible by the application.</remarks>
        /// <param name="id">The unique identifier of the user for whom the profile image is being uploaded.</param>
        /// <param name="file">The image file to upload. Must not be null or empty.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.  Returns <see
        /// cref="BadRequestObjectResult"/> if the file is null or empty.  Returns <see cref="OkObjectResult"/> with the
        /// file path if the upload is successful.</returns>
        [HttpPost("{id}/upload")]
        public async Task<IActionResult> UploadProfileImage(Guid id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty");

            var filePath = Path.Combine("Uploads", $"{id}_{file.FileName}");
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var result = await _mediator.Send(new UploadProfileImageCommand(id, file,filePath));

            if (!result)
                return NotFound("Profile not found");

            return Ok(new { filePath });
        }

    }
}
