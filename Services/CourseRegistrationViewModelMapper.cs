using Domain.Entities;
using ViewModel;

namespace Services
{
    internal static class CourseRegistrationViewModelMapper
    {
        public static CourseRegistrationViewModel Map(
            CourseRegistration registration,
            IEnumerable<TimeSlot> timeSlots)
        {
            return new CourseRegistrationViewModel
            {
                SectionId = registration.CourseSectionId,
                CourseId = registration.CourseSection.CourseId,
                CourseName = registration.CourseSection.Course.Name,
                CreditHrs = registration.CourseSection.Course.CreditHrs,
                TimeSlots = timeSlots
                    .OrderBy(timeSlot => timeSlot.Day)
                    .ThenBy(timeSlot => timeSlot.StartTime)
                    .Select(timeSlot => new TimeSlotViewModel
                    {
                        Day = timeSlot.Day,
                        StartTime = timeSlot.StartTime,
                        EndTime = timeSlot.EndTime,
                        InstructorName = timeSlot.InstructorName
                    })
                    .ToList(),
                DateRegistered = registration.LastModified
            };
        }
    }
}
