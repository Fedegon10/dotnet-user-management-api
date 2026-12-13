using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace UserManagement.Api;

[ApiController]
[Route("api/users")]
public sealed class UsersController(UserStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<User>> GetAll() => Ok(store.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = store.Get(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create(UserRequest input)
    {
        var clean = Normalize(input);
        if (!ValidateNormalized(clean)) return ValidationProblem(ModelState);
        var user = store.Create(clean);
        if (user is null) return Conflict(new { message = "Email already exists." });
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, UserRequest input)
    {
        var clean = Normalize(input);
        if (!ValidateNormalized(clean)) return ValidationProblem(ModelState);
        var result = store.Update(id, clean);
        if (result.Duplicate) return Conflict(new { message = "Email already exists." });
        if (result.User is null) return NotFound();
        return Ok(result.User);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!store.Delete(id)) return NotFound();
        return NoContent();
    }

    private static UserInput Normalize(UserRequest input) => new()
    {
        Name = input.Name?.Trim() ?? string.Empty,
        Email = input.Email?.Trim().ToLowerInvariant() ?? string.Empty
    };

    private bool ValidateNormalized(UserInput input)
    {
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(input, new ValidationContext(input), results, true))
            return true;

        foreach (var result in results)
            foreach (var member in result.MemberNames.DefaultIfEmpty(string.Empty))
                ModelState.AddModelError(member, result.ErrorMessage ?? "Invalid value.");

        return false;
    }
}
