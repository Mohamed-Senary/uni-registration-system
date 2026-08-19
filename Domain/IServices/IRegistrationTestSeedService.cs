using Shared.Domain;

namespace Domain.IServices
{
    public interface IRegistrationTestSeedService
    {
        Task<ServiceReturn<Dictionary<string, int>>> SeedRegistrationScenarios();
    }
}
