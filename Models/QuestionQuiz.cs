namespace AstroCadet.Models;

/// <summary>
/// Question à choix multiples avec indice de l'astronaute et explication pédagogique.
/// </summary>
public class QuestionQuiz
{
    public int Id { get; set; }
    public string Enonce { get; set; } = string.Empty;
    public List<string> Choix { get; set; } = new();
    public int IndexBonneReponse { get; set; }
    public string IndiceAstronaute { get; set; } = string.Empty;
    public string ExplicationPedagogique { get; set; } = string.Empty;
}
