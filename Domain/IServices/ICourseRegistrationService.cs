using Shared.Domain;
using ViewModel;

namespace Domain.IServices
{
    public interface ICourseRegistrationService
    {
        Task<ServiceReturn<RegistrationResultViewModel>> Register(
            int studentId,
            int sectionId
        );

        Task<ServiceReturn<int>> Flush(int studentId);
    }
}
