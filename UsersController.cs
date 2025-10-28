
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;


[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
  // private static List<User> users = new();

  private static List<User> users = new List<User>
{
    new User { Id = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@techhive.com", Department = "Human Resources" },
    new User { Id = 2, FirstName = "Bob", LastName = "Smith", Email = "bob.smith@techhive.com", Department = "IT" },
    new User { Id = 3, FirstName = "Carol", LastName = "Williams", Email = "carol.williams@techhive.com", Department = "Finance" },
    new User { Id = 4, FirstName = "David", LastName = "Brown", Email = "david.brown@techhive.com", Department = "Marketing" },
    new User { Id = 5, FirstName = "Eve", LastName = "Davis", Email = "eve.davis@techhive.com", Department = "Operations" }
};

  [HttpGet]
  public ActionResult<IEnumerable<User>> GetAllUsers() => Ok(users);

  [HttpGet("{id}")]
  public ActionResult<User> GetUserById(int id)
  {
    try
    {
      var user = users.FirstOrDefault(u => u.Id == id);
      return user is null ? NotFound($"User with ID {id} not found.") : Ok(user);
    }
    catch (Exception ex)
    {
      return StatusCode(500, $"Internal server error: {ex.Message}");
    }
  }


  [HttpPost]
  public ActionResult<User> CreateUser([FromBody] User newUser)
  {
    if (!ModelState.IsValid)
      return BadRequest(ModelState);

    newUser.Id = users.Count + 1;
    users.Add(newUser);
    return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
  }

  [HttpPut("{id}")]
  public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
  {
    if (!ModelState.IsValid)
      return BadRequest(ModelState);

    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return NotFound();

    user.FirstName = updatedUser.FirstName;
    user.LastName = updatedUser.LastName;
    user.Email = updatedUser.Email;
    user.Department = updatedUser.Department;

    return NoContent();
  }

  [HttpDelete("{id}")]
  public IActionResult DeleteUser(int id)
  {
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return NotFound();

    users.Remove(user);
    return NoContent();
  }
}