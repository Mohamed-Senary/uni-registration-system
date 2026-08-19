using Domain.Entities;
using Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.IServices
{
    public interface ITemplateService
    {
        public Task<ServiceReturn<TempEntity>> TestTemp();
        public Task<ServiceReturn<int>> SeedTestStudent();
    }
}
