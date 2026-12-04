namespace EngiMind.Entities.Entities;

public sealed class EngineeringField
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Category> Categories { get; set; } = [];
    public ICollection<Conversation> Conversations { get; set; } = [];
}
