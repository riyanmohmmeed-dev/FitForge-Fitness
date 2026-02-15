using FitForge.Core.Enums;

namespace FitForge.Core.Entities;

public class Exercise
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public BodyPart BodyPart { get; set; }
    public string? Equipment { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public string? SetsRepsTemplate { get; set; }
    public string? Instructions { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsProOnly { get; set; }
    public bool IsEliteOnly { get; set; }
}
