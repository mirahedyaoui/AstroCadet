namespace AstroCadet.Models;

/// <summary>
/// Affirmation Vrai ou Faux accompagnée de son explication pédagogique.
/// </summary>
public class QuestionVraiFaux
{
    public int Id { get; set; }
    public string Affirmation { get; set; } = string.Empty;
    public bool EstVrai { get; set; }
    public string ExplicationPedagogique { get; set; } = string.Empty;
}
