using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTO;
using ApiEcommerce.Repository.IRepository;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiEcommerce.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private string? secretKey;

        public UserRepository(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:SecretKey");
        }
        public User GetUser(int id)
        {
            return _db.Users.FirstOrDefault(u=> u.Id == id);
        }

        public ICollection<User> GetUsers()
        {
            return _db.Users.OrderBy(u => u.Name).ToList();
        }

        public bool IsUniqueUSer(string username)
        {
            return !_db.Users.Any(u => u.UserName.ToLower().Trim() == username.ToLower().Trim());
        }

        public async Task<UserLoginResponseDTO> Login(UserLoginDTO userLoginDTO)
        {
            if (string.IsNullOrEmpty(userLoginDTO.Username))
            {
                return new UserLoginResponseDTO()
                {
                    Token = "",
                    User = null,
                    Message = "El UserName es requerido."
                };
            }
            var user = await _db.Users.FirstOrDefaultAsync<User>(u=> u.UserName.ToLower().Trim() ==
                            userLoginDTO.Username.ToLower().Trim());
            if (user is null)
            {
                return new UserLoginResponseDTO()
                {
                    Token = "",
                    User = null,
                    Message = "UserName No encontrado."
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(userLoginDTO.Password, user.Password))
            {
                return new UserLoginResponseDTO()
                {
                    Token = "",
                    User = null,
                    Message = "Credenciales incorrectas."
                };
            }

            //Genracion JWT
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("Secret Key no configurada.");
            }
            var handlerToken = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id.ToString()),
                    new Claim("username", user.UserName),
                    new Claim(ClaimTypes.Role, user.Role??string.Empty),
                }
                ),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials =  new SigningCredentials( new SymmetricSecurityKey(key),
                                                SecurityAlgorithms.HmacSha256Signature),
            };
            var token = handlerToken.CreateToken(tokenDescriptor);
            return new UserLoginResponseDTO()
            {
                Token = handlerToken.WriteToken(token),
                User = new UserRegisterDTO()
                {
                    UserName = user.UserName,
                    Name = user.Name,
                    Role = user.Role
                    ,Password = user.Password ?? ""
                },
                Message = "Usuario logueado correctamente."
            };

        }

        public async Task<User> Register(CreateUserDTO createUserDTO)
        {
            var encriptedPassword = BCrypt.Net.BCrypt.HashPassword(createUserDTO.Password);
            var user = new User()
            {
                UserName = createUserDTO.Username,
                Name = createUserDTO.Name,
                Role = createUserDTO.Role
                //,Password = encriptedPassword
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;

        }


    }
}
