using Domain.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;

namespace API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationTestSeedController : ControllerBase
    {
        private readonly IRegistrationTestSeedService _seedService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<RegistrationTestSeedController> _logger;

        public RegistrationTestSeedController(
            IRegistrationTestSeedService seedService,
            IWebHostEnvironment environment,
            ILogger<RegistrationTestSeedController> logger)
        {
            _seedService = seedService;
            _environment = environment;
            _logger = logger;
        }

        [HttpPost("Seed")]
        public async Task<ServiceReturn<Dictionary<string, int>>> Seed()
        {
            var apiReturn = new ServiceReturn<Dictionary<string, int>>();

            if (!_environment.IsDevelopment())
            {
                apiReturn.AddError(
                    "Registration test scenarios can only be seeded in Development."
                );
                return apiReturn;
            }

            try
            {
                var serviceReturn = await _seedService.SeedRegistrationScenarios();
                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                apiReturn.Errors = serviceReturn.Errors;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding registration test scenarios");
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }
    }
}
