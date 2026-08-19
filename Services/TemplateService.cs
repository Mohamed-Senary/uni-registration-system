using Domain.Entities;
using Domain.IServices;
using Shared.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using ViewModel;

namespace Services
{

    public class TemplateService : ITemplateService
    {
        private readonly ILogger<TemplateService> _logger;
        private readonly IRepository<College> _collegeRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Student> _studentRepository;
        private readonly IPasswordHasher<Student> _passwordHasher;

        public TemplateService(
            ILogger<TemplateService> logger,
            IRepository<College> collegeRepository,
            IRepository<Department> departmentRepository,
            IRepository<Student> studentRepository,
            IPasswordHasher<Student> passwordHasher)
        {
            _logger = logger;
            _collegeRepository = collegeRepository;
            _departmentRepository = departmentRepository;
            _studentRepository = studentRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<ServiceReturn<TempEntity>> TestTemp()
        {
            try
            {
                _logger.LogInformation("Start Event");
                var model = new TempEntity();
                model.TempField = "Test ... Test ... 1 . 2 . 3";
                return new ServiceReturn<TempEntity>(count: 1, data: model);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error");
                var serviceReturn = new ServiceReturn<TempEntity>();
                serviceReturn.AddTechnicalError();
                return serviceReturn;
            }
        }

        public async Task<ServiceReturn<int>> SeedTestStudent()
        {
            try
            {
                const string collegeName = "Test College";
                const string departmentName = "Test Department";
                const string studentName = "Test Student";

                var college = (await _collegeRepository.FindBy(
                    college => college.Name == collegeName
                )).FirstOrDefault();

                if (college == null)
                {
                    college = new College
                    {
                        Name = collegeName,
                        LastModified = DateTime.UtcNow
                    };
                    await _collegeRepository.Insert(college);
                }

                var department = (await _departmentRepository.FindBy(
                    department => department.Name == departmentName
                    && department.CollegeId == college.Id
                )).FirstOrDefault();

                if (department == null)
                {
                    department = new Department
                    {
                        Name = departmentName,
                        CollegeId = college.Id,
                        LastModified = DateTime.UtcNow
                    };
                    await _departmentRepository.Insert(department);
                }

                var student = (await _studentRepository.FindBy(
                    student => student.Name == studentName
                    && student.DepartmentId == department.Id
                )).FirstOrDefault();

                if (student == null)
                {
                    student = new Student
                    {
                        Name = studentName,
                        DepartmentId = department.Id,
                        Period = 3,
                        Status = StudentStatus.Regular,
                        LastModified = DateTime.UtcNow
                    };
                    student.PasswordHash = _passwordHasher.HashPassword(student, "1234");
                    await _studentRepository.Insert(student);
                }

                return new ServiceReturn<int>(1, student.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding test student");
                var serviceReturn = new ServiceReturn<int>();
                serviceReturn.AddTechnicalError();
                return serviceReturn;
            }
        }
    }
}
