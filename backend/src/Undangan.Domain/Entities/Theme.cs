namespace Undangan.Domain.Entities;

public class Theme : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string FontFamily { get; set; } = string.Empty;
    public string HeadingFont { get; set; } = string.Empty;
    public string BodyFont { get; set; } = string.Empty;
    public string ColorPaletteJson { get; set; } = "{}"; // JSON: { primary, secondary, accent, background, text }
    public string? PreviewImage { get; set; }

    // Navigation
    public ICollection<Template> Templates { get; set; } = new List<Template>();
}
