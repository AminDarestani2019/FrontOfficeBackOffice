using FrontOfficeLink.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FrontOfficeLink.API.Persistence;

public class WFCaseLinkRepository
{
    private readonly AppDbContext _context;

    public WFCaseLinkRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get by Id
    public async Task<WFCaseLink?> GetByIdAsync(Guid id) =>
        await _context.WFCaseLinks.FindAsync(id);

    // Add new WFCaseLink
    public async Task AddAsync(WFCaseLink wfCaseLink)
    {
        _context.WFCaseLinks.Add(wfCaseLink);
        await _context.SaveChangesAsync();
    }

    // Optional: Get all links for a source case
    public async Task<List<WFCaseLink>> GetBySourceCaseIdAsync(long sourceCaseId) =>
        await _context.WFCaseLinks
                      .Where(x => x.SourceCaseId == sourceCaseId)
                      .ToListAsync();


    // Update an existing WFCaseLink
    public async Task UpdateAsync(WFCaseLink wfCaseLink)
    {
        _context.WFCaseLinks.Update(wfCaseLink);
        await _context.SaveChangesAsync();
    }

    // Optional: Delete a link
    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.WFCaseLinks.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
