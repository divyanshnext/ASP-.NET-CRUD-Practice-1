using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Practice.Models;
using Practice.Models.Data;
using Practice.Models.Data.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Practice.Controllers
{
    public class AuthController(AppDbContext _context) : Controller // This is MVC controller class that handles authentication-related actions. It inherits from the Controller base class, which provides methods and properties for handling HTTP requests and responses.
    {

        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill your name, blank is not allowed";
                return View("Register");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser == null)
            {
                var user = new User
                {
                    Email = dto.Email,
                    Password = dto.Password,
                    Username = dto.Username
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                //state management - tempdata viewdata viewbag - jb controller se view me data bhej rh ehai
                ViewBag.ErrorMessage = "User with this email already exists"; // direction -> controller to View
                return View("Register");
            }
            TempData["SuccessMessage"] = "User Created Successfully. Please log in";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            if(dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All the details";
                return View("Login");
            }

            var isUserExists = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if(isUserExists == null)
            {
                ViewBag.ErrorMessage = "User with this email does not exist";
                return View("Login");

            }
            else
            {
                if(isUserExists.Password == dto.Password)
                {
                    var token = GenerateJwtToken(dto); // Added this line after adding code of JWT authentication
                    Response.Cookies.Append("jwt_key", token, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.UtcNow.AddMinutes(30)
                    });

                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect password";
                    return View("Login");
                }
            }
        }

        private string GenerateJwtToken(UserDto dto)
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("ufCUK1zuWcr26RdpEAJs1VumIW8adnl0LJ1vZf2Jnem");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, dto.Email),
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };
            var token = jwtHandler.CreateToken(tokenDescriptor);
            return jwtHandler.WriteToken(token);
        }

        public IActionResult LogoutUser()
        {
            Response.Cookies.Delete("jwt_key");
            return RedirectToAction("Login");
        }
    }
}
