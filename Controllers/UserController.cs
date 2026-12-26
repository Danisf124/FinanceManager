using FinanceManager.Services.ServicesInterfaces;
using FinanceManager.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMonthlyReportService _monthlyReportService;

        public UserController(IUserService userService, IMonthlyReportService monthlyReportService)
        {
            _userService = userService;
            _monthlyReportService = monthlyReportService;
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
        public ActionResult<UserDto> GetUser(int id)
        {
            var user = _userService.GetUser(id);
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

        [HttpPost("report/{id}")]
        public ActionResult<MonthlyReportDto> CreateMonthlyReport(int id)
        {
            var report = _monthlyReportService.CreateMonthlyReport(id);
            if(report == null)
                return NotFound();
            return report;
        }

        [HttpPatch("name")]
        public IActionResult UpdateName(int userId, string name)
        {
            var update = _userService.UpdateName(userId, name);
            if(update == false)
                return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _userService.Delete(id);
            if(deleted == false)
                return NotFound();
            return Ok();
        }        
    }
}