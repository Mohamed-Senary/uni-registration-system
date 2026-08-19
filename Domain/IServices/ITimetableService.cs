using Shared.Domain;
using ViewModel;

namespace Domain.IServices
{
    public interface ITimetableService
    {
        Task<ServiceReturn<TimetableViewModel>> GetTimetable(int studentId);
    }
}
