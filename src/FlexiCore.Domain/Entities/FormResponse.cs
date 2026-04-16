using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FlexiCore.Domain.Entities;

public class FormResponse
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string TenantId { get; set; } = string.Empty;
    public string FormId { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public SubmitterInfo SubmitterInfo { get; set; } = new();
    public Dictionary<string, object> Data { get; set; } = new();
}

public class SubmitterInfo
{
    public string? Ip { get; set; }
    public string? UserAgent { get; set; }
}
