namespace AstroCadet.Models;

/// <summary>
/// Représente une étape spatiale (planète, astre ou notion astronomique) avec ses fiches et son mini-jeu associé.
/// </summary>
public class EtapeSpatiale
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string SousTitre { get; set; } = string.Empty;
    public string CouleurPrincipale { get; set; } = string.Empty;
    public string CouleurSecondaire { get; set; } = string.Empty;
    public string TypeVisuel { get; set; } = "Planete"; // "Planete" ou "Etoile"
    public bool EstDebloquee { get; set; }
    public bool EstTerminee { get; set; }
    public string Temperature { get; set; } = string.Empty;
    public string TypeAstre { get; set; } = string.Empty;
    public string DureeJour { get; set; } = string.Empty;
    public string AnecdoteEducative { get; set; } = string.Empty;
    public string TypeMiniJeu { get; set; } = "Quiz"; // "Fleches", "VraiFaux", "Quiz"

    public List<QuestionQuiz> QuestionsQuiz { get; set; } = new();
    public List<QuestionVraiFaux> QuestionsVraiFaux { get; set; } = new();
    public List<PaireFleche> PairesFleches { get; set; } = new();
}
