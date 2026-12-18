using FinanceManager.Models;
using FinanceManager.Services;
using FinanceManager.Data;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // api/user
        [HttpGet]
        public ActionResult<List<UserDto>> GetUsers()
        {
            var users = _userService.GetUsers();
            if(users.Count == 0)
                return Ok(users);
            return users;
        }

        //api/user/{id}
        [HttpGet("{id}")]
        public ActionResult<UserDto> GetUser(int userid)
        {
            var user = _userService.GetUser(userid);
            if(user == null)
                return NotFound();
            return user;
        }

        // api/user
        [HttpPost]
        public IActionResult AddUser(CreateUserDto newUser)
        {
            var created = _userService.AddUser(newUser);
            return CreatedAtAction(nameof(GetUser), new { id = created }, created);  
        }


    }
}