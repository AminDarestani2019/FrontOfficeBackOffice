using FrontOfficeLink.Application.DTOs;
using FrontOfficeLink.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using FrontOfficeLink.Application.Mappers;
using FrontOfficeLink.API.Persistence;
using FrontOfficeLink.Application.Services;

namespace FrontOfficeLink.API.Controllers;

[ApiController]
[Route("api/link")]
public class WorkflowCaselinkController : Controller
{
    private readonly WFCaseLinkRepository _repository;
    private readonly BackOfficeClient _backOfficeClient;
    private readonly ILogger<WorkflowCaselinkController> _logger;

    public WorkflowCaselinkController(
        WFCaseLinkRepository repository, 
        BackOfficeClient backOfficeClient,
        ILogger<WorkflowCaselinkController> logger)
    {
        _repository = repository;
        _backOfficeClient = backOfficeClient;
        _logger = logger;
    }

    // POST: api/link
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] WFCaseLinkDto dto)
    {
        if (dto == null)
            return BadRequest("DTO cannot be null.");
        //save in database
        WFCaseLink entity = dto.ToEntity();
        await _repository.AddAsync(entity);

        if (!Request.Headers.TryGetValue("X-Origin", out var origin) || origin != "BackOffice")
        {
            //send link
            try
            {
                await _backOfficeClient.SendLinkAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending link to FrontOffice");
            }
        }
        return Ok(entity.ToDto());
    }

    // GET: api/link/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        return Ok(entity.ToDto());
    }

    // GET: api/link/source/{sourceCaseId}
    [HttpGet("source/{sourceCaseId}")]
    public async Task<IActionResult> GetBySourceCaseId(long sourceCaseId)
    {
        var links = await _repository.GetBySourceCaseIdAsync(sourceCaseId);
        var dtos = links.Select(l => l.ToDto()).ToList();
        return Ok(dtos);
    }

    // PUT: api/link/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] WFCaseLinkDto dto)
    {
        if (dto == null)
            return BadRequest();

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        // Map changes from DTO to entity
        entity = dto.ToEntity();

        await _repository.UpdateAsync(entity);

        return Ok(entity.ToDto());
    }

    // DELETE: api/link/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
