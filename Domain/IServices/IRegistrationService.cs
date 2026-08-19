using ViewModel;
using Shared.Domain;
using Domain.Entities;
namespace Domain.IServices
{
    public interface IRegistrationService
    {
        public Task<ServiceReturn<EligibilityViewModel>> GetEligibility(int studentId);
        public Task<ServiceReturn<IEnumerable<CourseViewModel>>> Populate(int studentId);
        public Task<ServiceReturn<IEnumerable<SectionViewModel>>> GetSections(int courseId);
    }
}
