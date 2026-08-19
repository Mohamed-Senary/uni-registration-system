using Shared.UI;
using UI.Helpers;
using UI.HttpClientServices;
using ViewModel;

namespace UI.DataConsumers
{
    public class RegistrationConsumer
    {
        private readonly ApiService _apiService;

        public RegistrationConsumer(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<APIReturn<EligibilityViewModel>> GetEligibility()
        {
            return await _apiService.httpClient
                .GetJsonAsync<EligibilityViewModel>("api/Registration/Eligible");
        }

        public async Task<APIReturn<TimetableViewModel>> GetTimetable()
        {
            return await _apiService.httpClient
                .GetJsonAsync<TimetableViewModel>("api/Registration/Timetable");
        }

        public async Task<APIReturn<IEnumerable<CourseViewModel>>> Populate()
        {
            return await _apiService.httpClient
                .GetJsonAsync<IEnumerable<CourseViewModel>>("api/Registration/Populate");
        }

        public async Task<APIReturn<IEnumerable<SectionViewModel>>> GetSections(int courseId)
        {
            return await _apiService.httpClient
                .GetJsonAsync<IEnumerable<SectionViewModel>>(
                    $"api/Registration/GetSections/{courseId}"
                );
        }

        public async Task<APIReturn<RegistrationResultViewModel>> Register(int sectionId)
        {
            return await _apiService.httpClient
                .PostJsonAsync<RegistrationResultViewModel>(
                    $"api/Registration/Register/{sectionId}"
                );
        }

        public async Task<APIReturn<int>> Flush()
        {
            return await _apiService.httpClient
                .DeleteJsonAsync<int>("api/Registration/Flush");
        }
    }
}
