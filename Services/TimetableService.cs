using Domain;
using Domain.Entities;
using Domain.IServices;
using Microsoft.Extensions.Logging;
using Shared.Domain;
using ViewModel;

namespace Services
{
    public class TimetableService : ITimetableService
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Semester> _semesterRepository;
        private readonly IRepository<CourseRegistration> _courseRegistrationRepository;
        private readonly IRepository<TimeSlot> _timeSlotRepository;
        private readonly ILogger<TimetableService> _logger;

        public TimetableService(
            IRepository<Student> studentRepository,
            IRepository<Semester> semesterRepository,
            IRepository<CourseRegistration> courseRegistrationRepository,
            IRepository<TimeSlot> timeSlotRepository,
            ILogger<TimetableService> logger)
        {
            _studentRepository = studentRepository;
            _semesterRepository = semesterRepository;
            _courseRegistrationRepository = courseRegistrationRepository;
            _timeSlotRepository = timeSlotRepository;
            _logger = logger;
        }

        public async Task<ServiceReturn<TimetableViewModel>> GetTimetable(int studentId)
        {
            try
            {
                var student = await _studentRepository.FindByKey(studentId);
                if (student == null)
                {
                    var notFoundResult = new ServiceReturn<TimetableViewModel>();
                    notFoundResult.AddNotFoundError();
                    return notFoundResult;
                }

                var currentSemester = (await _semesterRepository.FindBy(
                    semester => semester.IsCurrent
                )).FirstOrDefault();

                if (currentSemester == null)
                {
                    return EmptyTimetable();
                }

                var registrationResult = await _courseRegistrationRepository.FindByInclude(
                    registration => registration.StudentId == studentId
                        && registration.CourseSection.SemesterId == currentSemester.Id,
                    "CourseSection.Course"
                );

                var registrations = registrationResult.Data
                    .OrderBy(registration => registration.CourseSection.Course.Name)
                    .ToList();

                if (!registrations.Any())
                {
                    return EmptyTimetable();
                }

                var sectionIds = registrations
                    .Select(registration => registration.CourseSectionId)
                    .ToHashSet();

                var timeSlots = await _timeSlotRepository.FindBy(
                    timeSlot => sectionIds.Contains(timeSlot.CourseSectionId)
                );

                var slotsBySection = timeSlots
                    .GroupBy(timeSlot => timeSlot.CourseSectionId)
                    .ToDictionary(group => group.Key, group => group.AsEnumerable());

                var timetable = new TimetableViewModel
                {
                    Registrations = registrations
                        .Select(registration => CourseRegistrationViewModelMapper.Map(
                            registration,
                            slotsBySection.GetValueOrDefault(
                                registration.CourseSectionId,
                                Enumerable.Empty<TimeSlot>()
                            )
                        ))
                        .ToList(),
                    TotalRegisteredHrs = RegistrationRules.CalculateRegisteredHours(
                        registrations
                    )
                };

                return new ServiceReturn<TimetableViewModel>(
                    timetable.Registrations.Count,
                    timetable
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error loading timetable for student {StudentId}",
                    studentId
                );

                var result = new ServiceReturn<TimetableViewModel>();
                result.AddTechnicalError();
                return result;
            }
        }

        private static ServiceReturn<TimetableViewModel> EmptyTimetable()
        {
            return new ServiceReturn<TimetableViewModel>(
                0,
                new TimetableViewModel()
            );
        }
    }
}
