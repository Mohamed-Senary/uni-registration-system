using Domain.Entities;
using Domain.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Shared.Domain;
using ViewModel;

namespace Services
{
    public class LoginService : ILoginService
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IPasswordHasher<Student> _passwordHasher;
        private readonly ILogger<LoginService> _logger;

        public LoginService(
            IRepository<Student> studentRepository,
            IPasswordHasher<Student> passwordHasher,
            ILogger<LoginService> logger)
        {
            _studentRepository = studentRepository;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<ServiceReturn<Student>> Login(LoginViewModel loginViewModel)
        {
            try
            {
                var students = await _studentRepository.FindByInclude(
                    student => student.Id == loginViewModel.StudentId,
                    "Department,Department.College"
                );

                var student = students.Data.FirstOrDefault();
                if (student == null)
                {
                    return UnauthorizedResult();
                }

                var verificationResult = _passwordHasher.VerifyHashedPassword(
                    student,
                    student.PasswordHash,
                    loginViewModel.Pin
                );

                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    return UnauthorizedResult();
                }

                return new ServiceReturn<Student>(1, student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error logging in student {StudentId}",
                    loginViewModel.StudentId
                );

                var result = new ServiceReturn<Student>();
                result.AddTechnicalError();
                return result;
            }
        }

        private static ServiceReturn<Student> UnauthorizedResult()
        {
            var result = new ServiceReturn<Student>();
            result.AddError(new Error("Invalid student ID or PIN")
            {
                Code = "Unauthorized"
            });
            return result;
        }
    }
}
