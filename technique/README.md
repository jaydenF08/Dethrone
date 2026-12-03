# Technique

## Équipements

Les numéros entre parenthèses renvoient au plan d'implantation (section **Plans**).

- **Ordinateur** – x1 (15)
  Utilité : Fait tourner le serveur du jeu (Node.js) et affiche l'écran principal et la Galerie en plein écran sur les deux projecteurs.

- **Epson PowerLite 990U Projector** – x1 (3)
  Utilité : Projeter le jeu (décompte, « FRAPPEZ ! », résultats) sur l'écran au-dessus du trône.

- **Epson PowerLite 535W Projector** – x1 (5)
  Utilité : Projeter la Galerie des Règnes (les blasons des anciens rois) sur le mur du fond.

- **Écran de projection à enrouleur** – x2 (2, 4)
  Utilité : Un au-dessus du trône, un sur le mur du fond. Suspendus à la grille.

- **Sender / Receiver HDMI** – x2 paires
  Utilité : Envoyer l'image de l'ordinateur aux projecteurs en passant par la Salle Matrice.

- **Haut-parleur** – x2 (7)
  Utilité : Diffuser les tambours, le « FRAPPEZ ! » et la fanfare de victoire. Un de chaque côté du trône pour que le son vienne du duel.

- **Carte son Behringer UMC202HD** – x1
  Utilité : Transmettre le son de l'ordinateur aux haut-parleurs.

- **Câble XLR** – x2
  Utilité : Connecter la carte son aux haut-parleurs.

- **Câble Ethernet** – x5
  Utilité : Relier les senders et receivers à la Salle Matrice, et l'ordinateur au routeur WiFi.

- **Routeur WiFi** – x1 (15)
  Utilité : Créer le réseau **DETHRONE**. Les téléphones des joueurs s'y connectent pour ouvrir la page du jeu.

- **Téléphones des joueurs**
  Utilité : C'est le **capteur** du projet. Fixé sur l'épée, le téléphone reconnaît l'Attaque, la Parade et la Feinte avec son accéléromètre et son gyroscope. Aucune application à installer : on scanne un code QR.

- **Épée en carton** – x4 (13)
  Utilité : Le joueur y fixe son téléphone avec deux élastiques. 1 pour le roi, 1 pour le challenger, 2 de rechange.

- **Spotlight** – x1 (6)
  Utilité : Éclairer le trône pour qu'on le voie dès l'entrée. Il reste allumé tout le temps, sans contrôle par l'ordinateur.

- **Trône et piédestal** – x1 chacun (1, 9)
  Utilité : Le roi est devant le trône, le challenger sur le piédestal, à 3,2 m l'un de l'autre pour que les épées ne se touchent jamais.

- **Tapis** – x3 (8, 10, 11)
  Utilité : Un tapis de piste entre le trône et le piédestal, un tapis bleu pour les Fidèles et un rouge pour les Rebelles.

- **Poteaux à cordon** – x8 (12)
  Utilité : Former la file d'attente des challengers. Le code QR du défi est sur le premier poteau.

- **Affiche avec codes QR** – x1 (14)
  Utilité : Code QR du WiFi et règles du duel, à l'entrée.

- **Multiprise / rallonge électrique**
  Utilité : Alimenter l'ordinateur, les haut-parleurs et le routeur.

## Logiciels

- **Node.js + Socket.IO**
  Serveur du jeu : garde le roi, la file d'attente et le score des manches, et envoie tout en temps réel aux téléphones et aux écrans.

- **Navigateur du téléphone** (Safari ou Chrome)
  Page de l'épée : lit l'accéléromètre et le gyroscope pour reconnaître le geste.

- **Google Chrome** (plein écran)
  Projection de l'écran principal et de la Galerie.

- **Visual Studio Code**
  Programmation (JavaScript, HTML, CSS).

- **SketchUp**
  Maquette 3D du studio et plan d'implantation.

- **Photoshop & Illustrator**
  Création des icônes, de l'interface et des blasons.

- **Langages de programmation**
  JavaScript, HTML, CSS

## Synoptique

```mermaid
flowchart TB
    PRISE["Prise électrique"] --> PC["Ordinateur<br/>serveur du jeu"]
    PC -->|"HDMI"| TX1["Sender HDMI 1"]
    PC -->|"HDMI"| TX2["Sender HDMI 2"]
    PC -->|"USB"| SON["Carte son"]
    PC -->|"Ethernet"| RT["Routeur WiFi"]
    TX1 -->|"Ethernet"| MAT["Salle Matrice"]
    TX2 -->|"Ethernet"| MAT
    MAT -->|"Ethernet"| RX1["Receiver HDMI 1"]
    MAT -->|"Ethernet"| RX2["Receiver HDMI 2"]
    RX1 -->|"HDMI"| P1["Projecteur 1<br/>écran du trône"]
    RX2 -->|"HDMI"| P2["Projecteur 2<br/>Galerie"]
    SON -->|"XLR"| HP1["Haut-parleur 1"]
    SON -->|"XLR"| HP2["Haut-parleur 2"]
    RT -.->|"WiFi"| T1["Téléphone du roi<br/>sur l'épée"]
    RT -.->|"WiFi"| T2["Téléphone du challenger<br/>sur l'épée"]
```

- La vidéo part de l'ordinateur en HDMI vers un sender, passe par la Salle Matrice en Ethernet, puis un receiver la renvoie en HDMI au projecteur.
- Le son passe par la carte son Behringer UMC202HD, puis par des câbles XLR jusqu'aux haut-parleurs.
- Les téléphones se connectent au routeur en WiFi. Ils envoient le geste reconnu au serveur et reçoivent le signal « FRAPPEZ ! » par **Socket.IO** (WebSocket).
- La page du jeu est en **https://**, sinon le téléphone ne donne pas accès à ses capteurs de mouvement.

## Plans

![Plan d'implantation à l'échelle](img/plan-implantation.svg)

| N° | Élément | N° | Élément |
| --: | -- | --: | -- |
| 1 | Trône (code QR du trône) | 9 | Piédestal du challenger |
| 2 | Écran du trône | 10 | Tapis des Fidèles (bleu) |
| 3 | Projecteur 1 (grille) | 11 | Tapis des Rebelles (rouge) |
| 4 | Écran de la Galerie | 12 | File d'attente (code QR du défi) |
| 5 | Projecteur 2 (grille) | 13 | Épées en carton |
| 6 | Spotlight sur le trône | 14 | Affiche (code QR du WiFi, règles) |
| 7 | Haut-parleurs | 15 | Ordinateur et routeur WiFi |
| 8 | Piste du duel | 16 | Entrée |

- **Tout est sur un seul axe** : entrée, file, piédestal, trône, écran. On comprend le jeu en entrant.
- **Parcours** : le visiteur scanne l'affiche, prend une épée, fait la file, puis se bat. Les spectateurs vont sur le tapis de leur camp.
- **Sécurité** : 3,2 m entre les deux joueurs et 1 m libre autour de la piste. Aucun câble ne traverse la piste ni les tapis.

![Le studio vide](img/studio-vide.webp)

*Le studio de départ : cyclo à gauche, grille au plafond, entrée en avant à droite.*

![Vue d'ensemble](img/maquette-vue-ensemble.webp)

*Vue d'ensemble de l'installation.*

![Le duel](img/maquette-plongee.webp)

*Le roi devant le trône, le challenger sur le piédestal, les Fidèles et les Rebelles de chaque côté, la file d'attente.*

![Vue depuis l'entrée](img/maquette-vue-entree.webp)

*Ce que voit le visiteur en entrant.*

![Vue de côté](img/maquette-cote.webp)

*Vue de côté : la file, la Galerie et l'ordinateur.*

![Vue depuis la file](img/maquette-duel.webp)

*Le point de vue d'un challenger qui attend son tour.*

## Budget

Le matériel technique (ordinateur, projecteurs, écrans, haut-parleurs, carte son, câbles, spotlight) est celui du studio. Le budget ne compte que ce qu'il faut acheter ou fabriquer.

| Produit | Quantité | Prix estimé |
| -- | -- | -- |
| Trône (bois, mousse, peinture dorée) | x1 | ~150 $ |
| Piédestal rond en contreplaqué | x1 | ~40 $ |
| Tapis de piste | x1 | ~50 $ |
| Tapis bleu et tapis rouge | x2 | ~80 $ |
| Poteaux à cordon | x8 | ~160 $ |
| Épées en carton (carton récupéré, élastiques, dragonnes) | x4 | ~15 $ |
| Routeur WiFi | x1 | ~80 $ |
| Impression de l'affiche et des codes QR | x1 | ~20 $ |
| Ruban à tapis (gaffer) | x1 | ~15 $ |
| **Total** | | **~610 $** |

Prix avant taxes, à vérifier en magasin. Les logiciels sont gratuits ou déjà fournis par le Collège.
