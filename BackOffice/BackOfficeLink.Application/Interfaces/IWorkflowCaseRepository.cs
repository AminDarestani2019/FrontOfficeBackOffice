using BackOfficeLink.Domain.Entities;

namespace BackOfficeLink.Application.Interfaces;

public interface IWorkflowCaseRepository
{
    Task<WorkflowCase?> GetByIdAsync(Guid id);
    Task AddAsync(WorkflowCase workflowCase);
}
