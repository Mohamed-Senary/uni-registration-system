using Domain.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;
using ViewModel;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILogger<TestController> _logger;
        private readonly ITemplateService _templateService;

        public TestController(ILogger<TestController> logger, ITemplateService templateService)
        {
            _logger = logger;
            _templateService = templateService;
        }

        [Authorize]
        [HttpGet("TestGet")]
        public async Task<ServiceReturn<TemplateViewModel>> TestGet()
        {
            ServiceReturn<TemplateViewModel> apiReturn = new ServiceReturn<TemplateViewModel>();
            _logger.LogInformation("Get API call");
            try
            {
                var serviceRet = await _templateService.TestTemp();
                if (serviceRet.HasErrors)
                {
                    apiReturn.Errors = serviceRet.Errors;
                    return apiReturn;
                }
                var model = new TemplateViewModel()
                {
                    TempField = serviceRet.Data.TempField
                };
                apiReturn.Data = model;
                apiReturn.Count = 1;
                return apiReturn;
            }
            catch(Exception e)
            {
                _logger.LogError(e, "Error Getting} API call");
                apiReturn.Data = new TemplateViewModel();
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }

        [AllowAnonymous]
        [HttpPost("SeedTestStudent")]
        public async Task<ServiceReturn<int>> SeedTestStudent()
        {
            var apiReturn = new ServiceReturn<int>();

            try
            {
                var serviceReturn = await _templateService.SeedTestStudent();
                if (serviceReturn.HasErrors)
                {
                    apiReturn.Errors = serviceReturn.Errors;
                    return apiReturn;
                }

                apiReturn.Data = serviceReturn.Data;
                apiReturn.Count = serviceReturn.Count;
                return apiReturn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding test student");
                apiReturn.AddTechnicalError();
                return apiReturn;
            }
        }
    }
}
