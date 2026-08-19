using Domain;
using Domain.Entities;
using Domain.IServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Domain;
using System.Data;
using ViewModel;

namespace Services
{
    public class CourseRegistrationService : ICourseRegistrationService
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Semester> _semesterRepository;
        private readonly IRepository<CourseSection> _courseSectionRepository;
        private readonly IRepository<Prerequisite> _prerequisiteRepository;
        private readonly IRepository<CourseHistory> _courseHistoryRepository;
        private readonly IRepository<TimeSlot> _timeSlotRepository;
        private readonly DbContext _dbContext;
        private readonly ILogger<CourseRegistrationService> _logger;

        public CourseRegistrationService(
            IRepository<Student> studentRepository,
            IRepository<Semester> semesterRepository,
            IRepository<CourseSection> courseSectionRepository,
            IRepository<Prerequisite> prerequisiteRepository,
            IRepository<CourseHistory> courseHistoryRepository,
            IRepository<TimeSlot> timeSlotRepository,
            DbContext dbContext,
            ILogger<CourseRegistrationService> logger)
        {
            _studentRepository = studentRepository;
            _semesterRepository = semesterRepository;
            _courseSectionRepository = courseSectionRepository;
            _prerequisiteRepository = prerequisiteRepository;
            _courseHistoryRepository = courseHistoryRepository;
            _timeSlotRepository = timeSlotRepository;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<ServiceReturn<RegistrationResultViewModel>> Register(
            int studentId,
            int sectionId)
        {
            try
            {
                var student = await _studentRepository.FindByKey(studentId);
                if (student == null)
                {
                    return NotFoundResult();
                }

                var currentSemester = (await _semesterRepository.FindBy(s => s.IsCurrent))
                    .FirstOrDefault();
                if (currentSemester == null)
                {
                    return BusinessError("No active semester is currently configured.");
                }

                var section = await _courseSectionRepository.FindByKey(sectionId, "Course");
                if (section == null || section.SemesterId != currentSemester.Id)
                {
                    return NotFoundResult();
                }

                var prerequisiteResult = await _prerequisiteRepository.FindByInclude(
                    prerequisite => prerequisite.Course1Id == section.CourseId,
                    "Course2"
                );
                var prerequisites = prerequisiteResult.Data.ToList();

                if (prerequisites.Any())
                {
                    var prerequisiteCourseIds = prerequisites
                        .Select(prerequisite => prerequisite.Course2Id)
                        .ToList();

                    var history = await _courseHistoryRepository.FindBy(
                        courseHistory => courseHistory.StudentId == studentId
                            && prerequisiteCourseIds.Contains(courseHistory.CourseId)
                    );

                    var passedPrerequisiteIds = history
                        .Where(courseHistory => RegistrationRules.IsPassingGrade(
                            courseHistory.Grade
                        ))
                        .Select(courseHistory => courseHistory.CourseId)
                        .ToHashSet();

                    var missingPrerequisiteNames = prerequisites
                        .Where(prerequisite => !passedPrerequisiteIds.Contains(
                            prerequisite.Course2Id
                        ))
                        .Select(prerequisite => prerequisite.Course2.Name)
                        .ToList();

                    if (missingPrerequisiteNames.Any())
                    {
                        return BusinessError(
                            $"Missing prerequisites: {string.Join(", ", missingPrerequisiteNames)}."
                        );
                    }
                }

                var newSectionSlots = (
                    await _timeSlotRepository.FindBy(
                        timeSlot => timeSlot.CourseSectionId == section.Id
                    )
                ).ToList();

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable
                );

                var currentRegistrations = await _dbContext.Set<CourseRegistration>()
                    .Where(registration => registration.StudentId == studentId
                        && registration.CourseSection.SemesterId == currentSemester.Id)
                    .Include(registration => registration.CourseSection)
                    .ThenInclude(courseSection => courseSection.Course)
                    .ToListAsync();

                if (currentRegistrations.Any(registration =>
                    registration.CourseSection.CourseId == section.CourseId))
                {
                    await transaction.RollbackAsync();
                    return BusinessError("You are already registered for this course.");
                }

                var registeredHours = RegistrationRules.CalculateRegisteredHours(
                    currentRegistrations
                );
                var newTotalHours = registeredHours + section.Course.CreditHrs;

                if (newTotalHours > RegistrationRules.MaximumCreditHours)
                {
                    await transaction.RollbackAsync();
                    return BusinessError(
                        $"Cannot register: would exceed {RegistrationRules.MaximumCreditHours} "
                        + $"credit hour limit (currently at {registeredHours}, "
                        + $"this course is {section.Course.CreditHrs})."
                    );
                }

                var registeredSectionIds = currentRegistrations
                    .Select(registration => registration.CourseSectionId)
                    .ToList();

                var existingSlots = registeredSectionIds.Any()
                    ? await _dbContext.Set<TimeSlot>()
                        .Where(timeSlot => registeredSectionIds.Contains(
                            timeSlot.CourseSectionId
                        ))
                        .ToListAsync()
                    : new List<TimeSlot>();

                var conflictingSlot = newSectionSlots.FirstOrDefault(newSlot =>
                    existingSlots.Any(existingSlot =>
                        RegistrationRules.HasTimeConflict(newSlot, existingSlot)
                    )
                );

                if (conflictingSlot != null)
                {
                    await transaction.RollbackAsync();
                    return BusinessError(
                        "Time conflict: this section overlaps with an already-registered "
                        + $"course on {conflictingSlot.Day}."
                    );
                }

                var enrolledCount = await _dbContext.Set<CourseRegistration>()
                    .CountAsync(registration => registration.CourseSectionId == section.Id);

                if (enrolledCount >= section.Capacity)
                {
                    await transaction.RollbackAsync();
                    return BusinessError(
                        $"Cannot register: section is full ({enrolledCount}/{section.Capacity})."
                    );
                }

                var registrationDate = DateTime.UtcNow;
                var registration = new CourseRegistration
                {
                    StudentId = studentId,
                    CourseSectionId = section.Id,
                    CourseSection = section,
                    LastModified = registrationDate
                };

                _dbContext.Set<CourseRegistration>().Add(registration);
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                var viewModel = new RegistrationResultViewModel
                {
                    Registration = CourseRegistrationViewModelMapper.Map(
                        registration,
                        newSectionSlots
                    ),
                    TotalRegisteredHrs = newTotalHours
                };

                return new ServiceReturn<RegistrationResultViewModel>(1, viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error registering student {StudentId} in section {SectionId}",
                    studentId,
                    sectionId
                );

                var result = new ServiceReturn<RegistrationResultViewModel>();
                result.AddTechnicalError();
                return result;
            }
        }

        public async Task<ServiceReturn<int>> Flush(int studentId)
        {
            try
            {
                var student = await _studentRepository.FindByKey(studentId);
                if (student == null)
                {
                    var result = new ServiceReturn<int>();
                    result.AddNotFoundError();
                    return result;
                }

                var currentSemester = (await _semesterRepository.FindBy(s => s.IsCurrent))
                    .FirstOrDefault();
                if (currentSemester == null)
                {
                    var result = new ServiceReturn<int>();
                    result.AddError("No active semester is currently configured.");
                    return result;
                }

                var registrations = await _dbContext.Set<CourseRegistration>()
                    .Where(registration => registration.StudentId == studentId
                        && registration.CourseSection.SemesterId == currentSemester.Id)
                    .ToListAsync();

                var removedCount = registrations.Count;
                if (removedCount > 0)
                {
                    _dbContext.Set<CourseRegistration>().RemoveRange(registrations);
                    await _dbContext.SaveChangesAsync();
                }

                return new ServiceReturn<int>(removedCount, removedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error flushing registrations for student {StudentId}",
                    studentId
                );

                var result = new ServiceReturn<int>();
                result.AddTechnicalError();
                return result;
            }
        }

        private static ServiceReturn<RegistrationResultViewModel> NotFoundResult()
        {
            var result = new ServiceReturn<RegistrationResultViewModel>();
            result.AddNotFoundError();
            return result;
        }

        private static ServiceReturn<RegistrationResultViewModel> BusinessError(
            string message)
        {
            var result = new ServiceReturn<RegistrationResultViewModel>();
            result.AddError(message);
            return result;
        }
    }
}
