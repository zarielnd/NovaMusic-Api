using Microsoft.AspNetCore.Mvc;

namespace User.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUser(string id)
    {
        return Ok(new
        {
            userId = id,
            username = "john_doe",
            email = "john@example.com",
            subscription = "Premium"
        });
    }

    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            userId = "current-user-123",
            username = "current_user",
            email = "user@example.com"
        });
    }
}