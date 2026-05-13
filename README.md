# Shoot or Die

Remake en Unity 2D du jeu "Shoot or Die" — duel de réaction au pistolet.
Tout est généré automatiquement par code, y compris les scènes Unity.

---

## Setup automatique (3 clics)

Tu as déjà installé Unity et ouvert le projet. Voici la suite :

### 1. Importer les ressources TextMeshPro

- Menu **Window → TextMeshPro → Import TMP Essential Resources**
- Clique sur **Import All** dans la fenêtre qui s'ouvre
- Attends que ça se termine (~30 secondes)

### 2. Lancer le setup automatique

- Menu **Tools → ShootOrDie → Setup All Scenes**
- Clique **Oui** dans la confirmation
- Le script crée les 3 scènes, les GameObjects, les composants et configure les Build Settings

Une fenêtre confirmera "Setup terminé" et la scène **MainMenu** s'ouvrira.

### 3. Tester

- Appuie sur le bouton **Play** (▶) en haut
- Clique **JOUER** → sélection de personnage → choisis-en un → **CONFIRMER**
- Le duel commence !

---

## Comment jouer

- Quand **"SHOOT!"** apparaît en vert → **clique immédiatement**
- Quand **"AVOID!"** apparaît en rouge → **ne clique pas**
- Plus tu progresses, plus le countdown se raccourcit

---

## Si tu veux modifier quelque chose

| Tu veux... | Va dans... |
|---|---|
| Changer la vitesse de difficulté | `GameManager` → champs `delayReductionPerRound`, etc. |
| Changer la probabilité Shoot vs Avoid | `DuelController` → champ `shootProbability` |
| Changer la fenêtre de réaction | `DuelController` → `reactionWindow` (0.5s par défaut) |
| Modifier les poses du stickman | `StickmanRenderer.cs` méthode `ApplyPose` |
| Changer les couleurs des 8 persos | `ShootOrDieSetup.cs` tableau `colors` |

Si tu modifies l'Editor script et veux régénérer les scènes : **Tools → ShootOrDie → Setup All Scenes**.

---

## Build PC

- Menu **File → Build Profiles** (ou **Build Settings** selon version)
- Platform **Windows** → **Build**
- Choisis un dossier (ex: `Builds/`)
- Lance le `.exe` généré

## Build Mobile (plus tard)

- Unity Hub → ton Unity 6 → **Add Modules** → coche **Android Build Support** (SDK + NDK + JDK)
- Dans Unity : **File → Build Profiles** → **Android** → **Switch Platform**
- Le code utilise déjà `Input.GetTouch(0)` — compatible tactile sans modification

---

## Architecture

```
Assets/
├── Editor/
│   └── ShootOrDieSetup.cs        ← génère tout le projet (menu Tools)
├── Scripts/
│   ├── GameManager.cs            ← singleton score/scènes/difficulté
│   ├── DuelController.cs         ← machine d'états du duel
│   ├── StickmanRenderer.cs       ← stickman procédural (LineRenderers)
│   ├── CharacterAnimator.cs      ← wrapper d'animation
│   ├── UIManager.cs              ← HUD + game over
│   ├── CharacterSelectManager.cs ← grille 2×4 + PlayerPrefs
│   └── MenuManager.cs            ← menu principal
└── Scenes/                        ← générées par le setup
    ├── MainMenu.unity
    ├── CharacterSelect.unity
    └── Game.unity
```

---

## Dépannage

**Erreur "The type or namespace 'TMPro' could not be found"**
→ Importe TextMeshPro Essentials (étape 1).

**Le menu "Tools → ShootOrDie" n'apparaît pas**
→ Attends que Unity finisse de compiler (regarde en bas à droite, l'icône doit s'arrêter de tourner). Si l'erreur persiste, vérifie la console (Window → General → Console).

**Erreur de compilation au Setup**
→ Ouvre la Console Unity et copie-moi l'erreur.

**Les stickmen sont invisibles en mode Play**
→ Vérifie dans la Hierarchy que `Player` et `Enemy` existent et que la caméra Main Camera est à Z = -10.
