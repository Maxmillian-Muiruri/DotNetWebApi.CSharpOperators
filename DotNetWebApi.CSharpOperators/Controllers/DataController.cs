using Microsoft.AspNetCore.Mvc;
using DotNetWebApi.CSharpOperators.Models;

namespace DotNetWebApi.CSharpOperators.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataController : ControllerBase
    {
        public List<User> Users { get; set; } = new()
        {
            new User { Id = 1, Name = "Fred", Email = "fred@gmail.com", Country = "Ghana" },
            new User { Id = 2, Name = "John Doe", Email = "john@gmail.com", Country = null },
            new User { Id = 3, Name = "Sarah", Email = "sarah@gmail.com", Country = "USA" },
            new User { Id = 4, Name = "Sam", Email = "sam@gmail.com", Country = "Nigeria" }
        };

        // 1. LAMBDA EXPRESSIONS (=>)
        [HttpGet("without-lambda")]
        public ActionResult<List<User>> GetAllWithoutLambda()
        {
            return Ok(Users);
        }

        [HttpGet("with-lambda")]
        public ActionResult<List<User>> GetAllWithLambda() => Ok(Users);

        [HttpGet("without-lambda/{id:int}")]
        public ActionResult<User> GetByIdWithoutLambda(int id)
        {
            var user = Users.FirstOrDefault(x => x.Id == id);
            if (user is null)
                return NotFound();

            return Ok(user);
        }

        [HttpGet("with-lambda/{id:int}")]
        public ActionResult<User> GetByIdWithLambda(int id) =>
            Users.FirstOrDefault(x => x.Id == id) is { } user ? Ok(user) : NotFound();

        // 2. NULL-COALESCING OPERATOR (??)
        [HttpGet("coalescing-country/{name}")]
        public ActionResult<string> GetCountryByName(string name)
        {
            var user = Users.FirstOrDefault(x =>
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

            if (user is null)
                return NotFound();

            return Ok(user.Country ?? "No country data");
        }

        [HttpGet("coalescing-count")]
        public ActionResult<int> GetCountWithCoalescing()
        {
            int? count = null;
            return Ok(count ?? Users.Count);
        }

        // 3. TERNARY OPERATOR (? :)
        [HttpGet("ternary-count")]
        public ActionResult<int> GetCountWithTernary()
        {
            int count = Users.Count;
            return Ok(count > 0 ? count : 1);
        }
    }
}
