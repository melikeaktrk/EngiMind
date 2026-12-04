namespace EngiMind.Entities.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<Conversation> Conversations { get; set; } = [];
    public ICollection<Document> UploadedDocuments { get; set; } = [];
    public ICollection<Feedback> Feedbacks { get; set; } = [];
}
