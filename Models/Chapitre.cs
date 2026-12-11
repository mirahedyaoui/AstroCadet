namespace AstroCadet.Models;

/// <summary>
/// Représente un chapitre thématique du parcours AstroCadet.
/// </summary>
public class Chapitre
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string ThemeCss { get; set; } = string.Empty;
    public string EquipementDebloque { get; set; } = string.Empty;
    public List<EtapeSpatiale> Etapes { get; set; } = new();
}
