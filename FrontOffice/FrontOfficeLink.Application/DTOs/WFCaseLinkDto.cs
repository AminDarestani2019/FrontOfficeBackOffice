using System.Text.Json.Serialization;
using FrontOfficeLink.Domain.Entities;
using FrontOfficeLink.Domain.Enums;

namespace FrontOfficeLink.Application.DTOs;

public class WFCaseLinkDto
{
    public long SourceCaseId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WFCaseLinkType LinkType { get; set; }

    public DateTime CreatedAt { get; set; }
    public long CreatedByUserId { get; set; }
    public long SourceMainEntityId { get; set; }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WFCaseLinkStatus Status { get; set; }

    public Guid SourceAppId { get; set; }

    public string SourceMainEntityName { get; set; } = "";

    public string SourceWFClassName { get; set; } = "";
}
