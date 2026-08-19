using Domain.Entities;
using Domain.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Domain;
using Shared.Global;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ViewModel;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly ILoginService _loginService;
        private readonly JwtSettings _jwtSettings;

        public AuthController(
            ILogger<AuthController> logger,
            ILoginService loginService,
            IOptions<JwtSettings> jwtOptions)
        {
            _logger = logger;
            _loginService = loginService;
            _jwtSettings = jwtOptions.Value;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ServiceReturn<AuthenticationViewModel>> Login(
            LoginViewModel loginViewModel)
        {
            var apiReturn = new ServiceReturn<AuthenticationViewModel>();

            try
            {
                var serviceReturn = await _loginService.Login(loginViewModel);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                var student = serviceReturn.Data;
                var authenticationViewModel = new AuthenticationViewModel
                {
                    Token = GenerateJwtToken(student),
                    StudentId = student.Id,
                    Name = student.Name,
                    DepartmentName = student.Department.Name,
                    CollegeName = student.Department.College.Name,
                    Period = student.Period
                };

                return serviceReturn.ToViewModel(authenticationViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in student");
                apiReturn.Data = new AuthenticationViewModel();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        private string GenerateJwtToken(Student student)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, student.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_jwtSettings.Key)
            );
            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
