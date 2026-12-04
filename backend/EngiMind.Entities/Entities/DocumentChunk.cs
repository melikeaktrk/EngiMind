namespace EngiMind.Entities.Entities;

public sealed class DocumentChunk
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? QdrantPointId { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<MessageSource> MessageSources { get; set; } = [];
}
