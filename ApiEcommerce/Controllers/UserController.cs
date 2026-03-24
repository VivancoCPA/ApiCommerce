using ApiEcommerce.Constans;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTO;
using ApiEcommerce.Repository;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    [ApiVersionNeutral]
    //[EnableCors(PolicyNames.AllowSpecificOrigin)]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserController(IUserRepository userRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<List<UserDTO>> Get()
        {
            var users = _userRepository.GetUsers();
            var usersDTO = _mapper.Map<List<UserDTO>>(users);
            return Ok(usersDTO);
        }

        [HttpGet("{userId}", Name = "GetUser")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<UserDTO> Get(string userId)
        {
            var user = _userRepository.GetUser(userId);
            if (user is null)
            {
                return NotFound($"Usuario con el Id {userId} No Existe");
            }
            var usertDTO = _mapper.Map<UserDTO>(user);

            return Ok(usertDTO);
        }

        [HttpPost(Name ="RegisterUser")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status201Created)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados d
        public async Task<IActionResult> Post([FromBody] CreateUserDTO createUserDTO )
        {
            if (createUserDTO is null|| !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (string.IsNullOrWhiteSpace(createUserDTO.Username))
            {
                return BadRequest("Username es requerido");
            }
            if (!_userRepository.IsUniqueUser(createUserDTO.Username))
            {
                ModelState.AddModelError("CustomError", "Usuario ya existe");
                return BadRequest(ModelState);
            }

            var result = await _userRepository.Register(createUserDTO);
            if (result is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al registrar el usuario");
            }

            return CreatedAtRoute("GetUser", new { userId = result.Id }, result);
        }

        [HttpPost("Login", Name = "LoginUser")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginUser([FromBody] UserLoginDTO userLoginDto)
        {
            if (userLoginDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await _userRepository.Login(userLoginDto);
            if (user == null)
            {
                return Unauthorized();
            }
            return Ok(user);
        }
    }
}
