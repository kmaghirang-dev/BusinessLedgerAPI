using BusinessLedger.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLedger.Domain.Constants;

namespace BusinessLedger.Domain.Interfaces
{
    public interface IProjectAuthorizationService
    {
        bool Authorize(Project project, ResourceOperation resourceOperation);
    }
}
