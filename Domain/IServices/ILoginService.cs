using Domain.Entities;
using Shared.Domain;
using ViewModel;

namespace Domain.IServices
{
    public interface ILoginService
    {
        Task<ServiceReturn<Student>> Login(LoginViewModel loginViewModel);
    }
}
