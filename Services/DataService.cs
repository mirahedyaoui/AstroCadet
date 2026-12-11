using AstroCadet.Models;

namespace AstroCadet.Services;

/// <summary>
/// Fournit l'ensemble des données pédagogiques et des mini-jeux des 11 étapes d'AstroCadet.
/// </summary>
public class DataService
{
    /// <summary>
    /// Retourne la liste complète des chapitres totalisant les 11 étapes individuelles du parcours continu.
    /// </summary>
    public List<Chapitre> GetChapitres()
    {
        return new List<Chapitre>
        {
            CreerChapitre1(),
            CreerChapitre2()
        };
    }

    private static Chapitre CreerChapitre1()
    {
        return new Chapitre
        {
            Id = 1,
            Titre = "Chapitre 1 : Les 8 Planètes du Système Solaire",
            ThemeCss = "theme-systeme-solaire",
            EquipementDebloque = "Jetpack Magnétique",
            Etapes = new List<EtapeSpatiale>
            {
                // Étape 1 : Mercure -> Fleches
                new EtapeSpatiale
                {
                    Id = 1,
                    Numero = 1,
                    Nom = "Mercure",
                    SousTitre = "La petite messagère criblée de cratères",
                    CouleurPrincipale = "#D4AF37",
                    CouleurSecondaire = "#6B7280",
                    TypeVisuel = "Planete",
                    EstDebloquee = true,
                    EstTerminee = false,
                    Temperature = "-180 °C la nuit à +430 °C le jour",
                    TypeAstre = "Planète tellurique (rocheuse)",
                    DureeJour = "59 jours terrestres",
                    AnecdoteEducative = "Mercure est la plus petite planète du Système solaire et la plus proche du Soleil : elle en fait le tour en seulement 88 jours, mais sans atmosphère pour retenir la chaleur, ses nuits sont glaciales !",
                    TypeMiniJeu = "Fleches",
                    PairesFleches = new List<PaireFleche>
                    {
                        new PaireFleche
                        {
                            Id = 1,
                            ElementGauche = "Position de Mercure",
                            ElementDroite = "La plus proche du Soleil",
                            ExplicationPedagogique = "Mercure est la toute première planète autour du Soleil, à environ 58 millions de km."
                        },
                        new PaireFleche
                        {
                            Id = 2,
                            ElementGauche = "Surface rocheuse",
                            ElementDroite = "Couverte de cratères",
                            ExplicationPedagogique = "Sans atmosphère épaisse pour freiner les météorites, son sol est criblé de cratères."
                        },
                        new PaireFleche
                        {
                            Id = 3,
                            ElementGauche = "Nuits sur Mercure",
                            ElementDroite = "Glaciales jusqu'à -180 °C",
                            ExplicationPedagogique = "Comme rien ne retient la chaleur la nuit, la température chute brutalement."
                        },
                        new PaireFleche
                        {
                            Id = 4,
                            ElementGauche = "Année mercurienne",
                            ElementDroite = "88 jours terrestres",
                            ExplicationPedagogique = "C'est la planète qui boucle son tour du Soleil le plus rapidement."
                        }
                    }
                },

                // Étape 2 : Vénus -> VraiFaux
                new EtapeSpatiale
                {
                    Id = 2,
                    Numero = 2,
                    Nom = "Vénus",
                    SousTitre = "L'étoile du berger brûlante et lumineuse",
                    CouleurPrincipale = "#FBBF24",
                    CouleurSecondaire = "#EA580C",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "+465 °C en moyenne",
                    TypeAstre = "Planète tellurique (rocheuse)",
                    DureeJour = "243 jours terrestres (rotation inverse)",
                    AnecdoteEducative = "Vénus est la planète la plus chaude du Système solaire ! Son épaisse couverture de nuages réfléchit tellement la lumière qu'elle brille comme un phare dans notre ciel du soir ou du matin.",
                    TypeMiniJeu = "VraiFaux",
                    QuestionsVraiFaux = new List<QuestionVraiFaux>
                    {
                        new QuestionVraiFaux
                        {
                            Id = 1,
                            Affirmation = "Vénus est la planète la plus chaude du Système solaire (+465 °C).",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Son atmosphère très épaisse piège la chaleur du Soleil comme une serre géante."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 2,
                            Affirmation = "Sur Vénus, le Soleil se lève à l'est et se couche à l'ouest comme sur Terre.",
                            EstVrai = false,
                            ExplicationPedagogique = "Faux ! Vénus tourne dans le sens inverse : là-bas, le Soleil se lève à l'ouest."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 3,
                            Affirmation = "Les nuages épais de Vénus la font briller très fort dans notre ciel.",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Sa couche de nuages réfléchit beaucoup la lumière solaire, d'où son surnom d'étoile du berger."
                        }
                    }
                },

                // Étape 3 : La Terre -> Quiz
                new EtapeSpatiale
                {
                    Id = 3,
                    Numero = 3,
                    Nom = "La Terre",
                    SousTitre = "Notre oasis bleue pleine de vie",
                    CouleurPrincipale = "#38BDF8",
                    CouleurSecondaire = "#10B981",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "+15 °C en moyenne",
                    TypeAstre = "Planète tellurique",
                    DureeJour = "23 h 56 min (environ 24 h)",
                    AnecdoteEducative = "La Terre est recouverte à environ 71 % d'eau liquide et protégée par un bouclier magnétique invisible qui dévie les vents solaires. C'est le seul astre connu à abriter la vie !",
                    TypeMiniJeu = "Quiz",
                    QuestionsQuiz = new List<QuestionQuiz>
                    {
                        new QuestionQuiz
                        {
                            Id = 1,
                            Enonce = "Quelle proportion de la surface terrestre est recouverte d'eau liquide ?",
                            Choix = new List<string>
                            {
                                "Environ 20 %",
                                "Environ 71 %",
                                "Environ 98 %"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "Pense à la couleur dominante de notre planète vue depuis l'espace : presque trois quarts d'océans !",
                            ExplicationPedagogique = "Environ 71 % de la surface de la Terre est recouverte d'océans et de mers, d'où son surnom de planète bleue."
                        },
                        new QuestionQuiz
                        {
                            Id = 2,
                            Enonce = "Qu'est-ce qui protège la Terre des vents solaires dangereux ?",
                            Choix = new List<string>
                            {
                                "Un bouclier magnétique invisible",
                                "Des anneaux de glace",
                                "Les cratères de la Lune"
                            },
                            IndexBonneReponse = 0,
                            IndiceAstronaute = "Notre planète agit comme un immense aimant qui dévie les particules venues du Soleil.",
                            ExplicationPedagogique = "Le champ magnétique terrestre forme un bouclier invisible autour de notre atmosphère."
                        },
                        new QuestionQuiz
                        {
                            Id = 3,
                            Enonce = "Combien de temps dure environ une rotation complète de la Terre (un jour) ?",
                            Choix = new List<string>
                            {
                                "10 heures",
                                "24 heures",
                                "59 jours"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "C'est exactement la durée d'une journée sur ta montre !",
                            ExplicationPedagogique = "La Terre tourne sur elle-même en 23 h 56 min, soit environ 24 heures."
                        }
                    }
                },

                // Étape 4 : Mars -> Fleches
                new EtapeSpatiale
                {
                    Id = 4,
                    Numero = 4,
                    Nom = "Mars",
                    SousTitre = "La planète rouge des rovers explorateurs",
                    CouleurPrincipale = "#EF4444",
                    CouleurSecondaire = "#B45309",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "-63 °C en moyenne",
                    TypeAstre = "Planète tellurique",
                    DureeJour = "24 h 37 min",
                    AnecdoteEducative = "Mars abrite le plus grand volcan du Système solaire : Olympus Mons, qui culmine à près de 21,9 km d'altitude, soit presque trois fois la hauteur de l'Everest !",
                    TypeMiniJeu = "Fleches",
                    PairesFleches = new List<PaireFleche>
                    {
                        new PaireFleche
                        {
                            Id = 1,
                            ElementGauche = "Couleur rouge",
                            ElementDroite = "Poussière riche en rouille (oxyde de fer)",
                            ExplicationPedagogique = "Le fer contenu dans les roches martiennes a rouillé et donne à Mars sa teinte rouge-ocre."
                        },
                        new PaireFleche
                        {
                            Id = 2,
                            ElementGauche = "Olympus Mons",
                            ElementDroite = "Plus grand volcan du Système solaire",
                            ExplicationPedagogique = "Il culmine à près de 21,9 km d'altitude, presque trois fois l'Everest !"
                        },
                        new PaireFleche
                        {
                            Id = 3,
                            ElementGauche = "Phobos et Déimos",
                            ElementDroite = "Les deux petites lunes de Mars",
                            ExplicationPedagogique = "Mars possède deux satellites naturels irréguliers et rocheux."
                        },
                        new PaireFleche
                        {
                            Id = 4,
                            ElementGauche = "Durée d'un jour martien",
                            ElementDroite = "24 h 37 min, presque comme la Terre",
                            ExplicationPedagogique = "Un jour sur Mars dure à peine 37 minutes de plus qu'une journée terrestre."
                        }
                    }
                },

                // Étape 5 : Jupiter -> VraiFaux
                new EtapeSpatiale
                {
                    Id = 5,
                    Numero = 5,
                    Nom = "Jupiter",
                    SousTitre = "La géante aux bandes nuageuses et tache rouge",
                    CouleurPrincipale = "#F59E0B",
                    CouleurSecondaire = "#9A3412",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "-110 °C au sommet des nuages",
                    TypeAstre = "Planète géante gazeuse",
                    DureeJour = "9 h 55 min",
                    AnecdoteEducative = "Jupiter est si immense qu'on pourrait y loger plus de 1 300 Terres ! Sa célèbre Grande Tache Rouge est un cyclone géant plus large que notre planète, actif depuis des siècles.",
                    TypeMiniJeu = "VraiFaux",
                    QuestionsVraiFaux = new List<QuestionVraiFaux>
                    {
                        new QuestionVraiFaux
                        {
                            Id = 1,
                            Affirmation = "Jupiter est si grande qu'on pourrait y placer plus de 1 300 planètes Terre.",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Jupiter est la plus grande et la plus massive des planètes du Système solaire."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 2,
                            Affirmation = "Un vaisseau spatial peut atterrir sur le sol rocheux solide de Jupiter.",
                            EstVrai = false,
                            ExplicationPedagogique = "Faux ! Jupiter est une géante gazeuse faite d'hydrogène et d'hélium : elle n'a pas de sol dur."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 3,
                            Affirmation = "La Grande Tache Rouge de Jupiter est une gigantesque tempête qui dure depuis des siècles.",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Cet immense cyclone est plus large que la planète Terre elle-même."
                        }
                    }
                },

                // Étape 6 : Saturne -> Quiz
                new EtapeSpatiale
                {
                    Id = 6,
                    Numero = 6,
                    Nom = "Saturne",
                    SousTitre = "La reine dorée aux anneaux majestueux",
                    CouleurPrincipale = "#FDE047",
                    CouleurSecondaire = "#CA8A04",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "-140 °C au sommet des nuages",
                    TypeAstre = "Planète géante gazeuse",
                    DureeJour = "10 h 33 min",
                    AnecdoteEducative = "Les splendides anneaux de Saturne s'étendent sur près de 280 000 km de large, mais ils sont parfois épais de seulement quelques dizaines de mètres et formés de glace et de roches !",
                    TypeMiniJeu = "Quiz",
                    QuestionsQuiz = new List<QuestionQuiz>
                    {
                        new QuestionQuiz
                        {
                            Id = 1,
                            Enonce = "De quoi sont principalement composés les célèbres anneaux de Saturne ?",
                            Choix = new List<string>
                            {
                                "D'anneaux en or massif",
                                "De milliards de morceaux de glace et de roches",
                                "De nuages de vapeur d'eau chaude"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "À -140 °C, l'eau est gelée très dur : imagine des milliards de glaçons spatiaux en orbite !",
                            ExplicationPedagogique = "Les anneaux ne sont pas solides : ils sont constitués de poussières, de roches et de blocs de glace."
                        },
                        new QuestionQuiz
                        {
                            Id = 2,
                            Enonce = "Quelle est l'épaisseur moyenne des anneaux de Saturne par rapport à leur largeur ?",
                            Choix = new List<string>
                            {
                                "Ils sont très fins : parfois quelques dizaines de mètres seulement",
                                "Ils sont plus épais que la planète elle-même",
                                "Ils mesurent exactement 100 000 km d'épaisseur"
                            },
                            IndexBonneReponse = 0,
                            IndiceAstronaute = "Relis l'anecdote de la fiche : ils sont gigantesques en largeur, mais très fins !",
                            ExplicationPedagogique = "Malgré leurs 280 000 km de largeur, les anneaux de Saturne sont extrêmement fins."
                        },
                        new QuestionQuiz
                        {
                            Id = 3,
                            Enonce = "Combien de temps dure un jour sur Saturne ?",
                            Choix = new List<string>
                            {
                                "10 h 33 min",
                                "48 heures",
                                "243 jours"
                            },
                            IndexBonneReponse = 0,
                            IndiceAstronaute = "Comme Jupiter, cette géante gazeuse tourne vite sur elle-même : un peu plus de 10 heures.",
                            ExplicationPedagogique = "Saturne effectue une rotation complète en seulement 10 h 33 min."
                        }
                    }
                },

                // Étape 7 : Uranus -> Fleches
                new EtapeSpatiale
                {
                    Id = 7,
                    Numero = 7,
                    Nom = "Uranus",
                    SousTitre = "La géante de glaces penchée sur le côté",
                    CouleurPrincipale = "#67E8F9",
                    CouleurSecondaire = "#0891B2",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "-195 °C en moyenne",
                    TypeAstre = "Planète géante de glaces",
                    DureeJour = "17 h 14 min",
                    AnecdoteEducative = "Uranus tourne sur elle-même presque couchée sur le côté (inclinée à 98°), ce qui lui donne un fin anneau presque vertical et des saisons qui durent 21 ans chacune !",
                    TypeMiniJeu = "Fleches",
                    PairesFleches = new List<PaireFleche>
                    {
                        new PaireFleche
                        {
                            Id = 1,
                            ElementGauche = "Inclinaison d'Uranus",
                            ElementDroite = "Couchée sur le côté à 98°",
                            ExplicationPedagogique = "Uranus semble rouler sur son orbite comme une bille géante."
                        },
                        new PaireFleche
                        {
                            Id = 2,
                            ElementGauche = "Anneau d'Uranus",
                            ElementDroite = "Fin et presque vertical",
                            ExplicationPedagogique = "Parce que la planète est basculée sur le côté, son anneau apparaît dressé à la verticale."
                        },
                        new PaireFleche
                        {
                            Id = 3,
                            ElementGauche = "Couleur bleu-cyan",
                            ElementDroite = "Causée par le gaz méthane",
                            ExplicationPedagogique = "Le méthane de son atmosphère absorbe le rouge et renvoie une lumière bleu-cyan pâle."
                        },
                        new PaireFleche
                        {
                            Id = 4,
                            ElementGauche = "Saisons sur Uranus",
                            ElementDroite = "Durent 21 ans chacune",
                            ExplicationPedagogique = "Son année très longue et son inclinaison donnent des saisons extrêmes."
                        }
                    }
                },

                // Étape 8 : Neptune -> VraiFaux
                new EtapeSpatiale
                {
                    Id = 8,
                    Numero = 8,
                    Nom = "Neptune",
                    SousTitre = "Le monde bleu profond aux vents supersoniques",
                    CouleurPrincipale = "#2563EB",
                    CouleurSecondaire = "#1E1B4B",
                    TypeVisuel = "Planete",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "-200 °C en moyenne",
                    TypeAstre = "Planète géante de glaces",
                    DureeJour = "16 h 06 min",
                    AnecdoteEducative = "Neptune est la planète la plus lointaine du Système solaire ! Ses tempêtes propulsent les vents les plus rapides de toutes les planètes, dépassant 2 000 km/h.",
                    TypeMiniJeu = "VraiFaux",
                    QuestionsVraiFaux = new List<QuestionVraiFaux>
                    {
                        new QuestionVraiFaux
                        {
                            Id = 1,
                            Affirmation = "Neptune est la planète la plus éloignée du Soleil dans notre Système solaire.",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Elle orbite à environ 4,5 milliards de kilomètres du Soleil."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 2,
                            Affirmation = "Les vents sur Neptune soufflent très doucement, comme une brise d'été.",
                            EstVrai = false,
                            ExplicationPedagogique = "Faux ! Neptune connaît les vents les plus rapides de toutes les planètes, dépassant 2 000 km/h."
                        },
                        new QuestionVraiFaux
                        {
                            Id = 3,
                            Affirmation = "Neptune est une planète géante de glaces très froide (-200 °C).",
                            EstVrai = true,
                            ExplicationPedagogique = "Vrai ! Elle reçoit très peu de chaleur du Soleil à cette immense distance."
                        }
                    }
                }
            }
        };
    }

    private static Chapitre CreerChapitre2()
    {
        return new Chapitre
        {
            Id = 2,
            Titre = "Chapitre 2 : Étoiles, Constellations & Lumière",
            ThemeCss = "theme-espace-profond",
            EquipementDebloque = "Visière Dorée",
            Etapes = new List<EtapeSpatiale>
            {
                // Étape 9 : Le Soleil & les Étoiles -> Quiz
                new EtapeSpatiale
                {
                    Id = 9,
                    Numero = 9,
                    Nom = "Le Soleil & les Étoiles",
                    SousTitre = "Température, fusion nucléaire et couleurs stellaires",
                    CouleurPrincipale = "#FACC15",
                    CouleurSecondaire = "#F97316",
                    TypeVisuel = "Etoile",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "5 500 °C en surface (Soleil) / jusqu'à 40 000 °C (étoiles bleues)",
                    TypeAstre = "Étoile naine jaune et familles d'étoiles",
                    DureeJour = "Environ 25 jours à l'équateur solaire",
                    AnecdoteEducative = "Dans l'espace, c'est l'inverse de nos robinets : les étoiles bleues sont les plus brûlantes et les étoiles rouges les moins chaudes ! Notre Soleil est une étoile naine jaune de température moyenne.",
                    TypeMiniJeu = "Quiz",
                    QuestionsQuiz = new List<QuestionQuiz>
                    {
                        new QuestionQuiz
                        {
                            Id = 1,
                            Enonce = "Quelle est la couleur des étoiles les plus chaudes de l'Univers ?",
                            Choix = new List<string>
                            {
                                "Rouge",
                                "Jaune",
                                "Bleue"
                            },
                            IndexBonneReponse = 2,
                            IndiceAstronaute = "Attention au piège : dans l'espace, c'est l'inverse de la couleur sur un robinet d'eau !",
                            ExplicationPedagogique = "Plus une étoile est chaude, plus sa lumière est énergétique : les étoiles bleues dépassent souvent 25 000 °C."
                        },
                        new QuestionQuiz
                        {
                            Id = 2,
                            Enonce = "Dans quelle catégorie classe-t-on notre Soleil ?",
                            Choix = new List<string>
                            {
                                "Une naine jaune",
                                "Une géante bleue",
                                "Une planète lumineuse"
                            },
                            IndexBonneReponse = 0,
                            IndiceAstronaute = "Regarde sa taille moyenne et sa belle couleur jaune dorée.",
                            ExplicationPedagogique = "Le Soleil est une étoile naine jaune âgée d'environ 4,6 milliards d'années."
                        },
                        new QuestionQuiz
                        {
                            Id = 3,
                            Enonce = "D'où provient l'énergie qui fait briller le Soleil ?",
                            Choix = new List<string>
                            {
                                "D'un feu de charbon géant",
                                "De la fusion nucléaire de l'hydrogène en hélium",
                                "De la réflexion de la lumière des planètes"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "Au cœur du Soleil, des atomes légers fusionnent ensemble sous une chaleur immense.",
                            ExplicationPedagogique = "Au cœur du Soleil, les atomes d'hydrogène fusionnent en hélium en libérant une lumière formidable."
                        }
                    }
                },

                // Étape 10 : Les Constellations -> Fleches
                new EtapeSpatiale
                {
                    Id = 10,
                    Numero = 10,
                    Nom = "Les Constellations",
                    SousTitre = "Amas d'étoiles reliées et repère de l'Étoile Polaire",
                    CouleurPrincipale = "#A855F7",
                    CouleurSecondaire = "#FDE047",
                    TypeVisuel = "Etoile",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "Environ 6 000 °C (Étoile Polaire)",
                    TypeAstre = "Constellations & Étoile supergéante",
                    DureeJour = "Rotation apparente du ciel : 23 h 56 min",
                    AnecdoteEducative = "L'Étoile Polaire (Polaris) reste presque immobile au nord toute la nuit car elle est alignée avec l'axe de rotation de la Terre. On la repère facilement grâce à la Grande Ourse !",
                    TypeMiniJeu = "Fleches",
                    PairesFleches = new List<PaireFleche>
                    {
                        new PaireFleche
                        {
                            Id = 1,
                            ElementGauche = "Étoile Polaire (Polaris)",
                            ElementDroite = "Indique toujours le Nord",
                            ExplicationPedagogique = "Située dans l'axe de rotation de la Terre, elle sert de boussole céleste la nuit."
                        },
                        new PaireFleche
                        {
                            Id = 2,
                            ElementGauche = "La Grande Ourse",
                            ElementDroite = "Aide à trouver Polaris",
                            ExplicationPedagogique = "En prolongeant cinq fois le bord de sa 'casserole', on pointe vers l'Étoile Polaire."
                        },
                        new PaireFleche
                        {
                            Id = 3,
                            ElementGauche = "Une constellation",
                            ElementDroite = "Dessin imaginaire reliant des étoiles",
                            ExplicationPedagogique = "Les anciens astronomes ont imaginé des figures dans le ciel pour mieux se repérer."
                        }
                    }
                },

                // Étape 11 : La Vitesse de la Lumière -> Quiz
                new EtapeSpatiale
                {
                    Id = 11,
                    Numero = 11,
                    Nom = "La Vitesse de la Lumière",
                    SousTitre = "Rayon lumineux stellaire et voyage dans le temps",
                    CouleurPrincipale = "#EC4899",
                    CouleurSecondaire = "#00E5FF",
                    TypeVisuel = "Etoile",
                    EstDebloquee = false,
                    EstTerminee = false,
                    Temperature = "Vide spatial : -270,4 °C (rayonnement cosmique)",
                    TypeAstre = "Phénomène physique et mesure cosmique",
                    DureeJour = "Soleil → Terre : 8 minutes et 20 secondes",
                    AnecdoteEducative = "La lumière fonce à près de 300 000 km par seconde ! Observer une étoile située à 100 années-lumière, c'est voir son image telle qu'elle était il y a 100 ans.",
                    TypeMiniJeu = "Quiz",
                    QuestionsQuiz = new List<QuestionQuiz>
                    {
                        new QuestionQuiz
                        {
                            Id = 1,
                            Enonce = "Quelle est environ la vitesse de la lumière dans le vide ?",
                            Choix = new List<string>
                            {
                                "300 000 kilomètres par heure",
                                "300 000 kilomètres par seconde",
                                "3 000 kilomètres par seconde"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "C'est tellement rapide qu'en UNE SEULE seconde, un rayon ferait plus de 7 fois le tour de la Terre !",
                            ExplicationPedagogique = "La lumière parcourt exactement 299 792 km en une seconde."
                        },
                        new QuestionQuiz
                        {
                            Id = 2,
                            Enonce = "Combien de temps met la lumière du Soleil pour atteindre la Terre ?",
                            Choix = new List<string>
                            {
                                "Environ 8 minutes et 20 secondes",
                                "Instantanément (0 seconde)",
                                "Environ 24 heures"
                            },
                            IndexBonneReponse = 0,
                            IndiceAstronaute = "Un peu moins de 10 minutes pour traverser 150 millions de kilomètres !",
                            ExplicationPedagogique = "La lumière solaire voyage pendant environ 8 minutes et 20 secondes avant de nous éclairer."
                        },
                        new QuestionQuiz
                        {
                            Id = 3,
                            Enonce = "Qu'est-ce qu'une année-lumière ?",
                            Choix = new List<string>
                            {
                                "Une durée égale à 365 jours solaires",
                                "La distance parcourue par la lumière en une année",
                                "L'âge d'une jeune étoile"
                            },
                            IndexBonneReponse = 1,
                            IndiceAstronaute = "Même s'il y a le mot 'année', les astronomes l'utilisent pour mesurer de très grandes longueurs !",
                            ExplicationPedagogique = "L'année-lumière est une unité de distance égale à environ 9 460 milliards de kilomètres."
                        }
                    }
                }
            }
        };
    }
}
