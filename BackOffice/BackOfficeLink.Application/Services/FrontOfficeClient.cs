using BackOfficeLink.Application.DTOs;
using System.Net.Http.Json;

namespace BackOfficeLink.Application.Services;

public class FrontOfficeClient
{
    private readonly HttpClient _httpClient;

    public FrontOfficeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendLinkAsync(WFCaseLinkDto dto)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/link");
        request.Content = JsonContent.Create(dto);
        request.Headers.Add("X-Origin", "BackOffice");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}
