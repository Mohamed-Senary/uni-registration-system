using Domain.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;
using System.Security.Claims;
using ViewModel;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly ILogger<RegistrationController> _logger;
        private readonly IRegistrationService _registrationService;
        private readonly ICourseRegistrationService _courseRegistrationService;
        private readonly ITimetableService _timetableService;

        public RegistrationController(
            ILogger<RegistrationController> logger,
            IRegistrationService registrationService,
            ICourseRegistrationService courseRegistrationService,
            ITimetableService timetableService)
        {
            _logger = logger;
            _registrationService = registrationService;
            _courseRegistrationService = courseRegistrationService;
            _timetableService = timetableService;
        }

        [HttpGet("Eligible")]
        public async Task<ServiceReturn<EligibilityViewModel>> Eligible()
        {
            var apiReturn = new ServiceReturn<EligibilityViewModel>();

            try
            {
                if (!TryGetStudentId(out var studentId))
                {
                    apiReturn.AddTechnicalError();
                    return apiReturn;
                }

                var serviceReturn = await _registrationService.GetEligibility(studentId);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking registration eligibility");
                apiReturn.Data = new EligibilityViewModel();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [HttpGet("Populate")]
        public async Task<ServiceReturn<IEnumerable<CourseViewModel>>> Populate()
        {
            var apiReturn = new ServiceReturn<IEnumerable<CourseViewModel>>();

            try
            {
                if (!TryGetStudentId(out var studentId))
                {
                    apiReturn.AddTechnicalError();
                    return apiReturn;
                }

                var serviceReturn = await _registrationService.Populate(studentId);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error populating courses");
                apiReturn.Data = Enumerable.Empty<CourseViewModel>();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [HttpGet("GetSections/{courseId}")]
        public async Task<ServiceReturn<IEnumerable<SectionViewModel>>> GetSections(int courseId)
        {
            var apiReturn = new ServiceReturn<IEnumerable<SectionViewModel>>();

            try
            {
                var serviceReturn = await _registrationService.GetSections(courseId);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error getting sections for course {CourseId}",
                    courseId
                );
                apiReturn.Data = Enumerable.Empty<SectionViewModel>();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [HttpGet("Timetable")]
        public async Task<ServiceReturn<TimetableViewModel>> Timetable()
        {
            var apiReturn = new ServiceReturn<TimetableViewModel>();

            try
            {
                if (!TryGetStudentId(out var studentId))
                {
                    apiReturn.AddTechnicalError();
                    return apiReturn;
                }

                var serviceReturn = await _timetableService.GetTimetable(studentId);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading current timetable");
                apiReturn.Data = new TimetableViewModel();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [HttpPost("Register/{sectionId:int}")]
        public async Task<ServiceReturn<RegistrationResultViewModel>> Register(int sectionId)
        {
            var apiReturn = new ServiceReturn<RegistrationResultViewModel>();

            try
            {
                if (!TryGetStudentId(out var studentId))
                {
                    apiReturn.AddTechnicalError();
                    return apiReturn;
                }

                var serviceReturn = await _courseRegistrationService.Register(
                    studentId,
                    sectionId
                );
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error registering in section {SectionId}",
                    sectionId
                );
                apiReturn.Data = new RegistrationResultViewModel();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [HttpDelete("Flush")]
        public async Task<ServiceReturn<int>> Flush()
        {
            var apiReturn = new ServiceReturn<int>();

            try
            {
                if (!TryGetStudentId(out var studentId))
                {
                    apiReturn.AddTechnicalError();
                    return apiReturn;
                }

                var serviceReturn = await _courseRegistrationService.Flush(studentId);
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error flushing current registrations");
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        private bool TryGetStudentId(out int studentId)
        {
            var studentIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(studentIdClaim, out studentId);
        }
    }
}
