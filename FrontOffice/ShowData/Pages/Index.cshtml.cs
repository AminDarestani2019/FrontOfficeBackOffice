using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FrontOfficeLink.API.Persistence;
using FrontOfficeLink.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using FrontOfficeLink.Domain.Enums;
using FrontOfficeLink.Application.DTOs;

namespace ShowData.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;

    public IndexModel(AppDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    [BindProperty]
    public WFCaseLinkDto NewLink { get; set; } = new WFCaseLinkDto
    {
        CreatedAt = DateTime.UtcNow,
        SourceAppId = Guid.NewGuid(),
        Status = WFCaseLinkStatus.Pending, // example default
        LinkType = WFCaseLinkType.Related // example default
    };
    public List<WFCaseLink> Links { get; set; } = new();

    private string apiUrl = "http://localhost:5143/api/link"; // replace with your API URL


    public async Task OnGetAsync()
    {
        Links = await _context.WFCaseLinks.ToListAsync();
    }


    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var response = await _httpClient.PostAsJsonAsync(apiUrl, NewLink);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToPage(); // refresh page
        }

        ModelState.AddModelError("", "Error inserting the new link.");
        await OnGetAsync();
        return Page();
    }

}
