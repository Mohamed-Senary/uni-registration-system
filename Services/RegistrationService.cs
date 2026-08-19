using Domain;
using Domain.Entities;
using Domain.IServices;
using Microsoft.Extensions.Logging;
using Shared.Domain;
using ViewModel;

namespace Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRepository<CourseSection> _courseSectionRepository;
        private readonly IRepository<Semester> _semesterRepository;
        private readonly IRepository<TimeSlot> _timeSlotRepository;
        private readonly IRepository<CourseRegistration> _courseRegistrationRepository;
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<DepartmentSemesterRegistration> _departmentSemesterRegistrationRepository;
        private readonly IRepository<DepartmentCoursePlan> _departmentCoursePlanRepository;
        private readonly IRepository<CourseHistory> _courseHistoryRepository;
        private readonly ILogger<RegistrationService> _logger;

        public RegistrationService(
            IRepository<CourseSection> courseSectionRepository,
            IRepository<Semester> semesterRepository,
            IRepository<TimeSlot> timeSlotRepository,
            IRepository<CourseRegistration> courseRegistrationRepository,
            IRepository<Student> studentRepository,
            IRepository<DepartmentSemesterRegistration> departmentSemesterRegistrationRepository,
            IRepository<DepartmentCoursePlan> departmentCoursePlanRepository,
            IRepository<CourseHistory> courseHistoryRepository,
            ILogger<RegistrationService> logger)
        {
            _courseSectionRepository = courseSectionRepository;
            _semesterRepository = semesterRepository;
            _timeSlotRepository = timeSlotRepository;
            _courseRegistrationRepository = courseRegistrationRepository;
            _studentRepository = studentRepository;
            _departmentSemesterRegistrationRepository = departmentSemesterRegistrationRepository;
            _departmentCoursePlanRepository = departmentCoursePlanRepository;
            _courseHistoryRepository = courseHistoryRepository;
            _logger = logger;
        }

        public async Task<ServiceReturn<EligibilityViewModel>> GetEligibility(int studentId)
        {
            try
            {
                var student = await _studentRepository.FindByKey(studentId);
                if (student == null)
                {
                    var result = new ServiceReturn<EligibilityViewModel>();
                    result.AddNotFoundError();
                    return result;
                }

                if (student.Status != StudentStatus.Regular)
                {
                    return new ServiceReturn<EligibilityViewModel>(
                        1,
                        new EligibilityViewModel
                        {
                            IsEligible = false,
                            Reason = $"Registration not allowed: student status is {student.Status}."
                        }
                    );
                }

                var currentSemester = (await _semesterRepository.FindBy(s => s.IsCurrent))
                    .FirstOrDefault();
                if (currentSemester == null)
                {
                    return new ServiceReturn<EligibilityViewModel>(
                        1,
                        new EligibilityViewModel
                        {
                            IsEligible = false,
                            Reason = "No semester is currently open."
                        }
                    );
                }

                var departmentRegistration = (
                    await _departmentSemesterRegistrationRepository.FindBy(
                        registration => registration.DepartmentId == student.DepartmentId
                            && registration.SemesterId == currentSemester.Id
                    )
                ).FirstOrDefault();

                if (departmentRegistration == null || !departmentRegistration.IsOpen)
                {
                    return new ServiceReturn<EligibilityViewModel>(
                        1,
                        new EligibilityViewModel
                        {
                            IsEligible = false,
                            Reason = "Registration is not currently open."
                        }
                    );
                }

                return new ServiceReturn<EligibilityViewModel>(
                    1,
                    new EligibilityViewModel
                    {
                        IsEligible = true,
                        Reason = null
                    }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error checking registration eligibility for student {StudentId}",
                    studentId
                );

                var result = new ServiceReturn<EligibilityViewModel>();
                result.AddTechnicalError();
                return result;
            }
        }

        public async Task<ServiceReturn<IEnumerable<CourseViewModel>>> Populate(int studentId)
        {
            try
            {
                var student = await _studentRepository.FindByKey(studentId);
                if (student == null)
                {
                    var result = new ServiceReturn<IEnumerable<CourseViewModel>>();
                    result.AddNotFoundError();
                    return result;
                }

                var coursePlanResult = await _departmentCoursePlanRepository.FindByInclude(
                    plan => plan.DepartmentId == student.DepartmentId
                        && plan.Period <= student.Period,
                    "Course"
                );
                var coursePlans = coursePlanResult.Data.ToList();

                if (!coursePlans.Any())
                {
                    return new ServiceReturn<IEnumerable<CourseViewModel>>(
                        0,
                        Enumerable.Empty<CourseViewModel>()
                    );
                }

                var eligibleCourseIds = coursePlans.Select(plan => plan.CourseId).ToList();

                var courseHistory = await _courseHistoryRepository.FindBy(
                    history => history.StudentId == studentId
                        && eligibleCourseIds.Contains(history.CourseId)
                );

                var passedCourseIds = courseHistory
                    .Where(history => RegistrationRules.IsPassingGrade(history.Grade))
                    .Select(history => history.CourseId)
                    .ToHashSet();

                var remainingCoursePlans = coursePlans
                    .Where(plan => !passedCourseIds.Contains(plan.CourseId))
                    .ToList();

                if (!remainingCoursePlans.Any())
                {
                    return new ServiceReturn<IEnumerable<CourseViewModel>>(
                        0,
                        Enumerable.Empty<CourseViewModel>()
                    );
                }

                var currentSemester = (await _semesterRepository.FindBy(s => s.IsCurrent))
                    .FirstOrDefault();
                if (currentSemester == null)
                {
                    return new ServiceReturn<IEnumerable<CourseViewModel>>(
                        0,
                        Enumerable.Empty<CourseViewModel>()
                    );
                }

                var remainingCourseIds = remainingCoursePlans
                    .Select(plan => plan.CourseId)
                    .ToList();

                var offeredCourseIds = (await _courseSectionRepository.FindBy(
                    section => section.SemesterId == currentSemester.Id
                        && remainingCourseIds.Contains(section.CourseId)
                ))
                    .Select(section => section.CourseId)
                    .ToHashSet();

                var courses = remainingCoursePlans
                    .Where(plan => offeredCourseIds.Contains(plan.CourseId))
                    .Select(plan => new CourseViewModel
                    {
                        CourseId = plan.Course.Id,
                        Name = plan.Course.Name,
                        CreditHrs = plan.Course.CreditHrs
                    })
                    .ToList();

                return new ServiceReturn<IEnumerable<CourseViewModel>>(
                    courses.Count,
                    courses
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error populating courses for student {StudentId}",
                    studentId
                );

                var result = new ServiceReturn<IEnumerable<CourseViewModel>>();
                result.AddTechnicalError();
                return result;
            }
        }

        public async Task<ServiceReturn<IEnumerable<SectionViewModel>>> GetSections(int courseId)
        {
            try
            {
                var currentSemester = (await _semesterRepository.FindBy(s => s.IsCurrent))
                    .FirstOrDefault();
                if (currentSemester == null)
                {
                    var result = new ServiceReturn<IEnumerable<SectionViewModel>>();
                    result.AddNotFoundError();
                    return result;
                }

                var sections = (await _courseSectionRepository.FindBy(
                    s => s.CourseId == courseId
                    && s.SemesterId == currentSemester.Id
                )).ToList();

                if (!sections.Any())
                {
                    var result = new ServiceReturn<IEnumerable<SectionViewModel>>();
                    result.AddNotFoundError();
                    return result;
                }

                var sectionIds = sections.Select(s => s.Id).ToList();

                var timeSlots = await _timeSlotRepository.FindBy(
                    ts => sectionIds.Contains(ts.CourseSectionId)
                );

                var registrations = await _courseRegistrationRepository.FindBy(
                    cr => sectionIds.Contains(cr.CourseSectionId)
                );

                var timeSlotsBySection = timeSlots.ToLookup(ts => ts.CourseSectionId);
                var registrationsBySection = registrations.ToLookup(cr => cr.CourseSectionId);

                var sectionViewModels = sections.Select(section => new SectionViewModel
                {
                    SectionId = section.Id,
                    Capacity = section.Capacity,
                    EnrolledCount = registrationsBySection[section.Id].Count(),
                    TimeSlots = timeSlotsBySection[section.Id]
                        .Select(timeSlot => new TimeSlotViewModel
                        {
                            Day = timeSlot.Day,
                            StartTime = timeSlot.StartTime,
                            EndTime = timeSlot.EndTime,
                            InstructorName = timeSlot.InstructorName
                        })
                        .ToList()
                }).ToList();

                return new ServiceReturn<IEnumerable<SectionViewModel>>(
                    sectionViewModels.Count,
                    sectionViewModels
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sections for course {CourseId}", courseId);
                var result = new ServiceReturn<IEnumerable<SectionViewModel>>();
                result.AddTechnicalError();
                return result;
            }

        }
    }
}
