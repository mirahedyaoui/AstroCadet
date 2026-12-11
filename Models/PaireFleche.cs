namespace AstroCadet.Models;

/// <summary>
/// Paire d'association pour le mini-jeu de flèches avec explication pédagogique.
/// </summary>
public class PaireFleche
{
    public int Id { get; set; }
    public string ElementGauche { get; set; } = string.Empty;
    public string ElementDroite { get; set; } = string.Empty;
    public string ExplicationPedagogique { get; set; } = string.Empty;
}
