using Domain.Entities;

namespace Domain
{
    public static class RegistrationRules
    {
        public const int MaximumCreditHours = 18;

        public static bool IsPassingGrade(Grade grade)
        {
            return grade != Grade.F
                && grade != Grade.W
                && grade != Grade.U;
        }

        public static bool HasTimeConflict(TimeSlot first, TimeSlot second)
        {
            return first.Day == second.Day
                && first.StartTime < second.EndTime
                && second.StartTime < first.EndTime;
        }

        public static int CalculateRegisteredHours(
            IEnumerable<CourseRegistration> registrations)
        {
            return registrations.Sum(
                registration => registration.CourseSection.Course.CreditHrs
            );
        }
    }
}
