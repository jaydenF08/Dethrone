# Esthétique

## Normes esthétiques de l’équipe

### 1. Direction artistique

Notre projet adopte un style médiéval et royal avec une interface minimaliste. Les couleurs sombres, les éléments dorés et les symboles simples évoquent la royauté tout en facilitant la compréhension du duel.

![Interface principale du duel](assets/ui.webp)

### 2. Palette de couleurs

| Couleur | Code HEX | Utilisation |
| --- | --- | --- |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#140E10;border:1px solid #888;border-radius:3px"></span> Noir brunâtre | `#140E10` | Arrière-plan |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#D9A441;border:1px solid #888;border-radius:3px"></span> Doré | `#D9A441` | Icônes et couronne |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#F2CD85;border:1px solid #888;border-radius:3px"></span> Doré clair | `#F2CD85` | Contours |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#382719;border:1px solid #888;border-radius:3px"></span> Brun foncé | `#382719` | Boutons et cartes |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#FFFFFF;border:1px solid #888;border-radius:3px"></span> Blanc | `#FFFFFF` | Textes |
| <span style="display:inline-block;width:24px;height:24px;vertical-align:middle;background:#F08080;border:1px solid #888;border-radius:3px"></span> Rouge clair | `#F08080` | Défaite |

Les codes couleurs sont approximatifs, à partir des maquettes.

### 3. Typographie

- **Cinzel** : titres principaux, pour une ambiance royale.
- **Lato** : instructions, boutons et textes secondaires, pour une lecture facile.

Les polices proposées restent à confirmer dans le fichier source.

### 4. Iconographie

| Attaque | Parade | Feinte |
| --- | --- | --- |
| ![Attaque](assets/attaque.webp) | ![Parade](assets/parade.webp) | ![Feinte](assets/feinte.webp) |
| Épée tenue en main | Bouclier protecteur | Flèche courbée |

Les pictogrammes sont dorés, plats et simples. La couronne représente la royauté. Éviter les textures réalistes et les détails complexes.

### 5. Boutons et éléments interactifs

![Bouton Confirmer](assets/confirmer.webp)

Les boutons utilisent un dégradé brun foncé, un contour doré et un texte blanc. Les boutons de navigation ont des extrémités angulaires, tandis que les cartes de sélection sont rectangulaires.

### 6. Composition des interfaces

- Format horizontal 16:9.
- Composition centrée et symétrique.
- Espacements réguliers et hiérarchie visuelle claire.
- Titre accompagné d’une couronne dorée.
- Utilisation de l’espace vide pour éviter de surcharger l’écran.

### 7. Écrans de victoire et de défaite

Les deux écrans conservent la même structure : couronne, titre, résultat central et bouton Rejouer.

**Victoire — contour doré**

![Écran de victoire](assets/ui-v.webp)

**Défaite — contour rouge**

![Écran de défaite](assets/ui-d.webp)

La couleur et le texte permettent ensemble de reconnaître immédiatement le résultat du duel.

### 8. Cohérence visuelle

Tous les membres de l’équipe doivent respecter la palette, les typographies, les formes et le style des icônes. Les nouveaux éléments graphiques doivent s’intégrer à l’identité existante sans ajouter de détails ou de couleurs inutiles.

### 9. Animation

### Sélection d’un geste

![Animation de sélection](assets/selection.webp)

Lorsqu’un joueur sélectionne Attaque, Parade ou Feinte, la carte choisie s’agrandit et son contour doré devient lumineux. Les autres cartes s’assombrissent pour mettre en évidence le choix. Cette capture illustre l’état sélectionné.

## Identité sonore

### 10. Ambiance et effets sonores

Le son complète l’univers médiéval et royal du duel. La musique installe une atmosphère solennelle, tandis que les effets de résultat distinguent la victoire de la défaite.

#### Ambiance

**Dark Souls 3 — Main Menu Theme (Acappella)** · 2 min 42 s

[Écouter l’ambiance](assets/ambiance.mp3)

Ambiance vocale sombre et solennelle, à utiliser en fond sonore pendant le duel, à un volume modéré.

#### Victoire

**Final Fantasy — Victory Fanfare** · 10,9 s

[Écouter l’effet de victoire](assets/victoire.mp3)

Fanfare de célébration à déclencher lorsque le joueur remporte le duel.

#### Défaite

**Game Fail Fanfare** · 7,7 s

[Écouter l’effet de défaite](assets/defaite.mp3)

Signal musical à déclencher lorsque le joueur perd le duel.

#### Scan du code QR et rejoindre la partie

**Dramatic Tension Drums**

[Écouter l’effet sonore](assets/dramatic-tension-drums.m4a)

Déclenché lorsqu’un joueur scanne le code QR et rejoint la partie. Il installe une ambiance de tension et annonce son arrivée.

#### Sélection d’un geste

**UI Sound Effect**

[Écouter l’effet sonore](assets/ui-sound-effect.m4a)

Déclenché lorsqu’un joueur sélectionne Attaque, Parade ou Feinte. Il confirme la sélection.

#### Avant la révélation des choix

**Drum Roll — Sound Effect**

[Écouter l’effet sonore](assets/drum-roll-sound-effect.mp3)

Déclenché avant la révélation des choix pour créer du suspense.

### 11. Règles d’intégration sonore

- Maintenir la musique de fond moins forte que les effets.
- Jouer chaque effet de résultat une seule fois, au moment de l’affichage de l’écran correspondant.
- Éviter les superpositions et les variations brusques de volume.

Les règles de mixage sont proposées. Les droits d’utilisation des pistes restent à vérifier.
