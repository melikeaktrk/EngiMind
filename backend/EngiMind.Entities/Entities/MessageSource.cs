namespace EngiMind.Entities.Entities;

public sealed class MessageSource
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public Message Message { get; set; } = null!;
    public Guid DocumentChunkId { get; set; }
    public DocumentChunk DocumentChunk { get; set; } = null!;
    public int SourceOrder { get; set; }
    public decimal RelevanceScore { get; set; }
}
