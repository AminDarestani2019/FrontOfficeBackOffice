using FrontOfficeLink.Domain.Entities;

namespace FrontOfficeLink.Application.Interfaces;

public interface IWorkflowCaseRepository
{
    Task<WorkflowCase?> GetByIdAsync(Guid id);
    Task AddAsync(WorkflowCase workflowCase);
}
