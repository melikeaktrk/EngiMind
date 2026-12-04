using EngiMind.Entities.Enums;

namespace EngiMind.Entities.Entities;

public sealed class Document
{
    public Guid Id { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public Guid UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DocumentProcessingStatus ProcessingStatus { get; set; }
    public string? ProcessingError { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public ICollection<DocumentChunk> Chunks { get; set; } = [];
}
