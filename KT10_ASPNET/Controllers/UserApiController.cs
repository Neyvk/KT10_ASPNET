using KT10_ASPNET.Models;
using KT10_ASPNET.Data;
using Microsoft.AspNetCore.Mvc;

namespace KT10_ASPNET.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(UserMemory.Users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = UserMemory.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return NotFound("Пользователь не найден");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            user.Id = UserMemory.Users.Count + 1;

            UserMemory.Users.Add(user);

            return Ok(user);
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            var user = UserMemory.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return NotFound("Пользователь не найден");

            user.Username = updatedUser.Username;
            user.Email = updatedUser.Email;
            user.Password = updatedUser.Password;

            return Ok(user);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = UserMemory.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return NotFound("Пользователь не найден");

            UserMemory.Users.Remove(user);

            return Ok("Пользователь удалён");
        }
    }
}
