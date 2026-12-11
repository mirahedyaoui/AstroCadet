namespace AstroCadet.Models;

/// <summary>
/// État courant du joueur et de sa progression dans AstroCadet.
/// </summary>
public class JoueurState
{
    private int _energieJetpack = 0;

    public string Pseudo { get; set; } = "Cadet Nova";
    public string CouleurCombinaison { get; set; } = "#00E5FF";

    /// <summary>
    /// Niveau d'énergie du jetpack (borné entre 0 et 100).
    /// </summary>
    public int EnergieJetpack
    {
        get => _energieJetpack;
        set => _energieJetpack = Math.Clamp(value, 0, 100);
    }

    public int EtapeActuelleId { get; set; } = 1;
    public bool HasVisiereDoree { get; set; }
    public List<int> CartesDebloqueesIds { get; set; } = new();
    public List<int> EtapesDebloqueesIds { get; set; } = new() { 1 };
}
