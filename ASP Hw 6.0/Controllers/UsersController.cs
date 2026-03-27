using ASPHw6._0.DTO;
using ASPHw6._0.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ASPHw6._0.Controllers
{
    namespace YourProjectName.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            private static List<User> users = new List<User>();
            private readonly IMapper _mapper;

            public UsersController(IMapper mapper)
            {
                _mapper = mapper;
            }

            [HttpGet]
            public ActionResult<IEnumerable<UserReadDTO>> GetUsers()
            {
                return Ok(_mapper.Map<IEnumerable<UserReadDTO>>(users));
            }

            [HttpGet("{id}")]
            public ActionResult<UserReadDTO> GetUser(int id)
            {
                var user = users.FirstOrDefault(x => x.Id == id);

                if (user == null)
                    return NotFound();

                return Ok(_mapper.Map<UserReadDTO>(user));
            }

            [HttpPost]
            public ActionResult<UserReadDTO> CreateUser(UserCreateDTO userDto)
            {
                var user = _mapper.Map<User>(userDto);

                user.Id = users.Count + 1;
                users.Add(user);

                return Ok(_mapper.Map<UserReadDTO>(user));
            }

            [HttpPut("{id}")]
            public IActionResult UpdateUser(int id, UserCreateDTO userDto)
            {
                var user = users.FirstOrDefault(x => x.Id == id);

                if (user == null)
                    return NotFound();

                _mapper.Map(userDto, user);

                return NoContent();
            }

            [HttpDelete("{id}")]
            public IActionResult DeleteUser(int id)
            {
                var user = users.FirstOrDefault(x => x.Id == id);

                if (user == null)
                    return NotFound();

                users.Remove(user);

                return NoContent();
            }
        }
    }
}
