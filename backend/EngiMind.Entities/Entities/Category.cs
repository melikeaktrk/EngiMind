namespace EngiMind.Entities.Entities;

public sealed class Category
{
    public int Id { get; set; }
    public int EngineeringFieldId { get; set; }
    public EngineeringField EngineeringField { get; set; } = null!;
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> Subcategories { get; set; } = [];
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Document> Documents { get; set; } = [];
}
