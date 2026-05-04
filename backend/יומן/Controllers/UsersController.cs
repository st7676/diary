using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using יומן.Models;

namespace יומן.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        //( DB זיכרון זמני במקום)
        private static List<User> users = new List<User>
        {
            new User{ Id = 1, Name = "משתמש ראשון" },
            new User { Id = 2, Name = "משתמש שני" },
            new User { Id = 3, Name = "משתמש שלישי" },
            new User { Id = 4, Name = "משתמש רביעי" }
        };

        // GET: api/users
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(users);
        }

        // POST: api/users
        [HttpPost]
        public IActionResult Add(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                return BadRequest("Name is required");

            user.Id = users.Count + 1;
            users.Add(user);

            return Ok(user);
        }
    }
}
