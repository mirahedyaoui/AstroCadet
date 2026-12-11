using AstroCadet.Models;

namespace AstroCadet.Services;

/// <summary>
/// Service d'état global de la session AstroCadet.
/// Gère l'état du joueur, la progression des chapitres et notifie les composants abonnés.
/// </summary>
public class GameStateService
{
    private readonly DataService _dataService;

    public JoueurState Joueur { get; private set; }
    public List<Chapitre> Chapitres { get; private set; }

    /// <summary>
    /// Événement déclenché à chaque modification de l'état de jeu pour rafraîchir l'interface.
    /// </summary>
    public event Action? OnChange;

    public GameStateService(DataService dataService)
    {
        _dataService = dataService;
        Joueur = new JoueurState();
        Chapitres = _dataService.GetChapitres();
    }

    public EtapeSpatiale? GetEtapeById(int etapeId)
    {
        return Chapitres
            .SelectMany(c => c.Etapes)
            .FirstOrDefault(e => e.Id == etapeId);
    }

    public EtapeSpatiale? GetEtapeActuelle()
    {
        return GetEtapeById(Joueur.EtapeActuelleId);
    }

    public void SelectionnerEtape(int etapeId)
    {
        var etape = GetEtapeById(etapeId);
        if (etape is null || !etape.EstDebloquee)
        {
            return;
        }

        Joueur.EtapeActuelleId = etapeId;
        NotifyStateChanged();
    }

    public int TerminerEtape(int etapeId)
    {
        var toutesEtapes = Chapitres.SelectMany(c => c.Etapes).OrderBy(e => e.Numero).ToList();
        var etape = toutesEtapes.FirstOrDefault(e => e.Id == etapeId);
        if (etape is null)
        {
            return 0;
        }

        var etaitDejaTerminee = etape.EstTerminee;
        etape.EstTerminee = true;

        if (!Joueur.CartesDebloqueesIds.Contains(etape.Id))
        {
            Joueur.CartesDebloqueesIds.Add(etape.Id);
        }

        if (!Joueur.EtapesDebloqueesIds.Contains(etape.Id))
        {
            Joueur.EtapesDebloqueesIds.Add(etape.Id);
        }

        int gainEnergie = 0;
        if (!etaitDejaTerminee)
        {
            int avant = Joueur.EnergieJetpack;
            if (toutesEtapes.All(e => e.EstTerminee))
            {
                Joueur.EnergieJetpack = 100;
            }
            else
            {
                Joueur.EnergieJetpack += 9;
            }

            gainEnergie = Joueur.EnergieJetpack - avant;
        }

        // Débloque l'étape suivante si elle existe
        var suivante = toutesEtapes.FirstOrDefault(e => e.Numero == etape.Numero + 1);
        if (suivante is not null)
        {
            suivante.EstDebloquee = true;
            if (!Joueur.EtapesDebloqueesIds.Contains(suivante.Id))
            {
                Joueur.EtapesDebloqueesIds.Add(suivante.Id);
            }

            Joueur.EtapeActuelleId = suivante.Id;

            // La Visière Dorée est débloquée automatiquement à partir de l'étape 9
            if (suivante.Numero >= 9)
            {
                Joueur.HasVisiereDoree = true;
            }
        }

        NotifyStateChanged();
        return gainEnergie;
    }

    /// <summary>
    /// Restaure l'état du joueur et synchronise le déblocage/validation des étapes depuis la sauvegarde.
    /// </summary>
    public void RestaurerEtat(JoueurState? sauvegarde)
    {
        if (sauvegarde is null)
        {
            return;
        }

        var toutesEtapes = Chapitres.SelectMany(c => c.Etapes).OrderBy(e => e.Numero).ToList();

        Joueur = new JoueurState
        {
            Pseudo = string.IsNullOrWhiteSpace(sauvegarde.Pseudo) ? "Cadet Nova" : sauvegarde.Pseudo.Trim(),
            CouleurCombinaison = string.IsNullOrWhiteSpace(sauvegarde.CouleurCombinaison) ? "#00E5FF" : sauvegarde.CouleurCombinaison,
            EnergieJetpack = sauvegarde.EnergieJetpack,
            EtapeActuelleId = sauvegarde.EtapeActuelleId > 0 ? sauvegarde.EtapeActuelleId : 1,
            HasVisiereDoree = sauvegarde.HasVisiereDoree,
            CartesDebloqueesIds = sauvegarde.CartesDebloqueesIds?.Distinct().ToList() ?? new List<int>(),
            EtapesDebloqueesIds = sauvegarde.EtapesDebloqueesIds?.Distinct().ToList() ?? new List<int> { 1 }
        };

        if (!Joueur.EtapesDebloqueesIds.Contains(1))
        {
            Joueur.EtapesDebloqueesIds.Add(1);
        }

        foreach (var etape in toutesEtapes)
        {
            etape.EstTerminee = Joueur.CartesDebloqueesIds.Contains(etape.Id);
            etape.EstDebloquee = etape.Numero == 1
                || etape.EstTerminee
                || Joueur.EtapesDebloqueesIds.Contains(etape.Id);
        }

        // Assurer le déblocage de l'étape suivant toute étape déjà terminée
        foreach (var etape in toutesEtapes.Where(e => e.EstTerminee))
        {
            var suivante = toutesEtapes.FirstOrDefault(s => s.Numero == etape.Numero + 1);
            if (suivante is not null)
            {
                suivante.EstDebloquee = true;
                if (!Joueur.EtapesDebloqueesIds.Contains(suivante.Id))
                {
                    Joueur.EtapesDebloqueesIds.Add(suivante.Id);
                }
            }
        }

        if (toutesEtapes.Any(e => e.Numero >= 9 && e.EstDebloquee) || Joueur.EtapeActuelleId >= 9)
        {
            Joueur.HasVisiereDoree = true;
        }

        // Vérifier que EtapeActuelleId pointe vers une étape débloquée valide
        if (!toutesEtapes.Any(e => e.Id == Joueur.EtapeActuelleId && e.EstDebloquee))
        {
            var cible = toutesEtapes.FirstOrDefault(e => e.EstDebloquee && !e.EstTerminee)
                        ?? toutesEtapes.LastOrDefault(e => e.EstDebloquee)
                        ?? toutesEtapes.First();
            Joueur.EtapeActuelleId = cible.Id;
        }

        NotifyStateChanged();
    }

    public void ModifierEnergieJetpack(int delta)
    {
        Joueur.EnergieJetpack += delta;
        NotifyStateChanged();
    }

    public void MettreAJourProfil(string pseudo, string couleurCombinaison)
    {
        if (!string.IsNullOrWhiteSpace(pseudo))
        {
            Joueur.Pseudo = pseudo.Trim();
        }

        if (!string.IsNullOrWhiteSpace(couleurCombinaison))
        {
            Joueur.CouleurCombinaison = couleurCombinaison;
        }

        NotifyStateChanged();
    }

    public void ReinitialiserPartie()
    {
        Joueur = new JoueurState();
        Chapitres = _dataService.GetChapitres();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
