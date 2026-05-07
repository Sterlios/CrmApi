using Microsoft.AspNetCore.Mvc;

namespace CrmApi.Api.Controllers;

[Route("[controller]/[action]")]
[ApiController]
public class UsersController: ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        // Sample data for demonstration purposes
        var users = new[]
        {
            new { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com" }
        };

        return Ok(users);
    }
}