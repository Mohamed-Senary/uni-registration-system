using Domain.Entities;
using Domain.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Domain;

namespace Services
{
    public class RegistrationTestSeedService : IRegistrationTestSeedService
    {
        public const string TestPin = "1234";

        private static readonly string[] ScenarioNames =
        {
            "student_regular_eligible",
            "student_dismissed",
            "student_status_withdrawn",
            "student_graduate",
            "student_dept_closed",
            "student_no_reg_window",
            "student_passed_course",
            "student_failed_prerequisite",
            "student_withdrawn_grade",
            "student_time_conflict",
            "student_full_section",
            "student_filler",
            "student_near_cap",
            "student_flush_test",
            "student_no_registrations"
        };

        private readonly DbContext _dbContext;
        private readonly IPasswordHasher<Student> _passwordHasher;
        private readonly ILogger<RegistrationTestSeedService> _logger;

        public RegistrationTestSeedService(
            DbContext dbContext,
            IPasswordHasher<Student> passwordHasher,
            ILogger<RegistrationTestSeedService> logger)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<ServiceReturn<Dictionary<string, int>>> SeedRegistrationScenarios()
        {
            try
            {
                var existingStudents = await _dbContext.Set<Student>()
                    .Where(student => ScenarioNames.Contains(student.Name))
                    .ToListAsync();

                if (existingStudents.Count == ScenarioNames.Length)
                {
                    return CreateResult(existingStudents);
                }

                if (existingStudents.Count > 0)
                {
                    var partialResult = new ServiceReturn<Dictionary<string, int>>();
                    partialResult.AddError(
                        "Registration test data is only partially seeded. "
                        + "Recreate the test database before seeding again."
                    );
                    return partialResult;
                }

                await using var transaction =
                    await _dbContext.Database.BeginTransactionAsync();

                var now = DateTime.UtcNow;

                var college = new College
                {
                    Name = "Registration Test Engineering",
                    LastModified = now
                };
                _dbContext.Set<College>().Add(college);
                await _dbContext.SaveChangesAsync();

                var computer = new Department
                {
                    Name = "Registration Test Computer",
                    CollegeId = college.Id,
                    LastModified = now
                };
                var mechanical = new Department
                {
                    Name = "Registration Test Mechanical",
                    CollegeId = college.Id,
                    LastModified = now
                };
                var civil = new Department
                {
                    Name = "Registration Test Civil",
                    CollegeId = college.Id,
                    LastModified = now
                };
                _dbContext.Set<Department>().AddRange(computer, mechanical, civil);
                await _dbContext.SaveChangesAsync();

                var currentSemester = new Semester
                {
                    Name = "Registration Test Current Semester",
                    IsCurrent = true,
                    LastModified = now
                };
                var pastSemester = new Semester
                {
                    Name = "Registration Test Past Semester",
                    IsCurrent = false,
                    LastModified = now
                };
                _dbContext.Set<Semester>().AddRange(currentSemester, pastSemester);
                await _dbContext.SaveChangesAsync();

                _dbContext.Set<DepartmentSemesterRegistration>().AddRange(
                    new DepartmentSemesterRegistration
                    {
                        DepartmentId = computer.Id,
                        SemesterId = currentSemester.Id,
                        IsOpen = true,
                        RegOpenFrom = now.AddDays(-5),
                        RegOpenTo = now.AddDays(5),
                        LastModified = now
                    },
                    new DepartmentSemesterRegistration
                    {
                        DepartmentId = mechanical.Id,
                        SemesterId = currentSemester.Id,
                        IsOpen = false,
                        RegOpenFrom = now.AddDays(-5),
                        RegOpenTo = now.AddDays(5),
                        LastModified = now
                    }
                );
                await _dbContext.SaveChangesAsync();

                var introProgramming = NewCourse("Intro Programming", 3, now);
                var dataStructures = NewCourse("Data Structures", 3, now);
                var algorithms = NewCourse("Algorithms", 3, now);
                var databases = NewCourse("Databases", 3, now);
                var physics = NewCourse("Intro Physics for CS", 4, now);
                var electiveSeminar = NewCourse("Elective Seminar", 3, now);
                var notOffered = NewCourse("Advanced Elective (Not Offered)", 3, now);
                var capstoneLab = NewCourse("Capstone Lab", 2, now);
                var statics = NewCourse("Statics", 3, now);

                _dbContext.Set<Course>().AddRange(
                    introProgramming,
                    dataStructures,
                    algorithms,
                    databases,
                    physics,
                    electiveSeminar,
                    notOffered,
                    capstoneLab,
                    statics
                );
                await _dbContext.SaveChangesAsync();

                _dbContext.Set<DepartmentCoursePlan>().AddRange(
                    NewCoursePlan(computer.Id, introProgramming.Id, 1, now),
                    NewCoursePlan(computer.Id, dataStructures.Id, 2, now),
                    NewCoursePlan(computer.Id, algorithms.Id, 3, now),
                    NewCoursePlan(computer.Id, databases.Id, 3, now),
                    NewCoursePlan(computer.Id, physics.Id, 1, now),
                    NewCoursePlan(computer.Id, electiveSeminar.Id, 5, now),
                    NewCoursePlan(computer.Id, notOffered.Id, 5, now),
                    NewCoursePlan(computer.Id, capstoneLab.Id, 5, now),
                    NewCoursePlan(mechanical.Id, statics.Id, 1, now)
                );

                _dbContext.Set<Prerequisite>().AddRange(
                    new Prerequisite
                    {
                        Course1Id = dataStructures.Id,
                        Course2Id = introProgramming.Id,
                        LastModified = now
                    },
                    new Prerequisite
                    {
                        Course1Id = algorithms.Id,
                        Course2Id = dataStructures.Id,
                        LastModified = now
                    }
                );
                await _dbContext.SaveChangesAsync();

                var introSection = NewSection(
                    introProgramming.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var dataStructuresSection = NewSection(
                    dataStructures.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var algorithmsSection = NewSection(
                    algorithms.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var databasesSection = NewSection(
                    databases.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var physicsSection = NewSection(
                    physics.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var electiveSection = NewSection(
                    electiveSeminar.Id,
                    currentSemester.Id,
                    30,
                    now
                );
                var capstoneSection = NewSection(
                    capstoneLab.Id,
                    currentSemester.Id,
                    1,
                    now
                );
                var pastIntroSection = NewSection(
                    introProgramming.Id,
                    pastSemester.Id,
                    30,
                    now
                );

                _dbContext.Set<CourseSection>().AddRange(
                    introSection,
                    dataStructuresSection,
                    algorithmsSection,
                    databasesSection,
                    physicsSection,
                    electiveSection,
                    capstoneSection,
                    pastIntroSection
                );
                await _dbContext.SaveChangesAsync();

                _dbContext.Set<TimeSlot>().AddRange(
                    NewTimeSlot(
                        introSection.Id,
                        DayOfWeek.Monday,
                        9,
                        10,
                        "Dr. Amr",
                        now
                    ),
                    NewTimeSlot(
                        dataStructuresSection.Id,
                        DayOfWeek.Tuesday,
                        9,
                        10,
                        "Dr. Sara",
                        now
                    ),
                    NewTimeSlot(
                        dataStructuresSection.Id,
                        DayOfWeek.Wednesday,
                        11,
                        12,
                        "Eng. Omar",
                        now
                    ),
                    NewTimeSlot(
                        algorithmsSection.Id,
                        DayOfWeek.Wednesday,
                        9,
                        10,
                        "Dr. Hany",
                        now
                    ),
                    NewTimeSlot(
                        databasesSection.Id,
                        DayOfWeek.Thursday,
                        11,
                        12,
                        "Dr. Mona",
                        now
                    ),
                    NewTimeSlot(
                        physicsSection.Id,
                        DayOfWeek.Friday,
                        9,
                        10,
                        "Dr. Khaled",
                        now
                    ),
                    NewTimeSlot(
                        electiveSection.Id,
                        DayOfWeek.Monday,
                        9,
                        10,
                        "Dr. Laila",
                        now
                    ),
                    NewTimeSlot(
                        capstoneSection.Id,
                        DayOfWeek.Saturday,
                        9,
                        10,
                        "Dr. Yara",
                        now
                    ),
                    NewTimeSlot(
                        pastIntroSection.Id,
                        DayOfWeek.Monday,
                        9,
                        10,
                        "Dr. Amr",
                        now
                    )
                );
                await _dbContext.SaveChangesAsync();

                Student MakeStudent(
                    string scenarioName,
                    Department department,
                    int period,
                    StudentStatus status)
                {
                    var student = new Student
                    {
                        Name = scenarioName,
                        DepartmentId = department.Id,
                        Period = period,
                        Status = status,
                        LastModified = now
                    };
                    student.PasswordHash = _passwordHasher.HashPassword(
                        student,
                        TestPin
                    );
                    return student;
                }

                var regular = MakeStudent(
                    "student_regular_eligible",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var dismissed = MakeStudent(
                    "student_dismissed",
                    computer,
                    6,
                    StudentStatus.Dismissed
                );
                var withdrawnStatus = MakeStudent(
                    "student_status_withdrawn",
                    computer,
                    6,
                    StudentStatus.Withdrawn
                );
                var graduate = MakeStudent(
                    "student_graduate",
                    computer,
                    6,
                    StudentStatus.Graduate
                );
                var departmentClosed = MakeStudent(
                    "student_dept_closed",
                    mechanical,
                    6,
                    StudentStatus.Regular
                );
                var noRegistrationWindow = MakeStudent(
                    "student_no_reg_window",
                    civil,
                    6,
                    StudentStatus.Regular
                );
                var passedCourse = MakeStudent(
                    "student_passed_course",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var failedPrerequisite = MakeStudent(
                    "student_failed_prerequisite",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var withdrawnGrade = MakeStudent(
                    "student_withdrawn_grade",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var timeConflict = MakeStudent(
                    "student_time_conflict",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var fullSection = MakeStudent(
                    "student_full_section",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var filler = MakeStudent(
                    "student_filler",
                    computer,
                    1,
                    StudentStatus.Regular
                );
                var nearCap = MakeStudent(
                    "student_near_cap",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var flushTest = MakeStudent(
                    "student_flush_test",
                    computer,
                    6,
                    StudentStatus.Regular
                );
                var noRegistrations = MakeStudent(
                    "student_no_registrations",
                    computer,
                    6,
                    StudentStatus.Regular
                );

                var students = new[]
                {
                    regular,
                    dismissed,
                    withdrawnStatus,
                    graduate,
                    departmentClosed,
                    noRegistrationWindow,
                    passedCourse,
                    failedPrerequisite,
                    withdrawnGrade,
                    timeConflict,
                    fullSection,
                    filler,
                    nearCap,
                    flushTest,
                    noRegistrations
                };

                _dbContext.Set<Student>().AddRange(students);
                await _dbContext.SaveChangesAsync();

                _dbContext.Set<CourseHistory>().AddRange(
                    NewCourseHistory(
                        passedCourse.Id,
                        introProgramming.Id,
                        pastSemester.Id,
                        Grade.A,
                        now
                    ),
                    NewCourseHistory(
                        failedPrerequisite.Id,
                        introProgramming.Id,
                        pastSemester.Id,
                        Grade.F,
                        now
                    ),
                    NewCourseHistory(
                        withdrawnGrade.Id,
                        introProgramming.Id,
                        pastSemester.Id,
                        Grade.W,
                        now
                    )
                );

                _dbContext.Set<CourseRegistration>().AddRange(
                    NewRegistration(filler.Id, capstoneSection.Id, now),
                    NewRegistration(timeConflict.Id, introSection.Id, now),
                    NewRegistration(nearCap.Id, introSection.Id, now),
                    NewRegistration(nearCap.Id, dataStructuresSection.Id, now),
                    NewRegistration(nearCap.Id, algorithmsSection.Id, now),
                    NewRegistration(nearCap.Id, databasesSection.Id, now),
                    NewRegistration(nearCap.Id, physicsSection.Id, now),
                    NewRegistration(flushTest.Id, introSection.Id, now),
                    NewRegistration(flushTest.Id, databasesSection.Id, now)
                );
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return CreateResult(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding registration test scenarios");
                var result = new ServiceReturn<Dictionary<string, int>>();
                result.AddTechnicalError();
                return result;
            }
        }

        private static ServiceReturn<Dictionary<string, int>> CreateResult(
            IEnumerable<Student> students)
        {
            var scenarioIds = students
                .OrderBy(student => Array.IndexOf(ScenarioNames, student.Name))
                .ToDictionary(student => student.Name, student => student.Id);

            return new ServiceReturn<Dictionary<string, int>>(
                scenarioIds.Count,
                scenarioIds
            );
        }

        private static Course NewCourse(
            string name,
            int creditHours,
            DateTime lastModified)
        {
            return new Course
            {
                Name = name,
                CreditHrs = creditHours,
                LastModified = lastModified
            };
        }

        private static DepartmentCoursePlan NewCoursePlan(
            int departmentId,
            int courseId,
            int period,
            DateTime lastModified)
        {
            return new DepartmentCoursePlan
            {
                DepartmentId = departmentId,
                CourseId = courseId,
                Period = period,
                LastModified = lastModified
            };
        }

        private static CourseSection NewSection(
            int courseId,
            int semesterId,
            int capacity,
            DateTime lastModified)
        {
            return new CourseSection
            {
                CourseId = courseId,
                SemesterId = semesterId,
                Capacity = capacity,
                LastModified = lastModified
            };
        }

        private static TimeSlot NewTimeSlot(
            int sectionId,
            DayOfWeek day,
            int startHour,
            int endHour,
            string instructor,
            DateTime lastModified)
        {
            return new TimeSlot
            {
                CourseSectionId = sectionId,
                Day = day,
                StartTime = TimeSpan.FromHours(startHour),
                EndTime = TimeSpan.FromHours(endHour),
                InstructorName = instructor,
                LastModified = lastModified
            };
        }

        private static CourseHistory NewCourseHistory(
            int studentId,
            int courseId,
            int semesterId,
            Grade grade,
            DateTime lastModified)
        {
            return new CourseHistory
            {
                StudentId = studentId,
                CourseId = courseId,
                SemesterId = semesterId,
                Grade = grade,
                LastModified = lastModified
            };
        }

        private static CourseRegistration NewRegistration(
            int studentId,
            int sectionId,
            DateTime lastModified)
        {
            return new CourseRegistration
            {
                StudentId = studentId,
                CourseSectionId = sectionId,
                LastModified = lastModified
            };
        }
    }
}
