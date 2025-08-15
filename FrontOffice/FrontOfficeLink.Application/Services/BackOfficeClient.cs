using FrontOfficeLink.Application.DTOs;
using System.Net.Http.Json;

namespace FrontOfficeLink.Application.Services;

public class BackOfficeClient
{
    private readonly HttpClient _httpClient;

    public BackOfficeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendLinkAsync(WFCaseLinkDto dto)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/link");
        request.Content = JsonContent.Create(dto);
        request.Headers.Add("X-Origin", "FrontOffice");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}
