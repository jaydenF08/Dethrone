# LE DUEL — Attaque · Parade · Feinte

Un roche-papier-ciseaux version escrime, jouable à la souris/au clavier **ou avec ton téléphone comme manette**.

## Ouvrir le projet

1. Dézippe le dossier `LeDuel` quelque part (pas dans OneDrive si possible).
2. **Unity Hub → Add → Add project from disk** → choisis le dossier `LeDuel`.
3. Le projet a été préparé pour **Unity 6 (6000.3)**. Si tu as une autre version de Unity 6, accepte quand le Hub demande de changer de version.
4. À la première ouverture, Unity télécharge les packages (Newtonsoft JSON, UI). Ça prend une minute. Ensuite la scène **Assets/LeDuel/Scenes/LeDuel.unity** se crée et s'ouvre toute seule.
   - Si elle ne s'ouvre pas : menu **Le Duel → Ouvrir la scène du jeu**.
5. Appuie sur **Play** ▶.

## Jouer sans téléphone (pour tester)

| Action | Souris | Clavier |
|---|---|---|
| Choisir | clic sur une carte | `1` Attaque · `2` Parade · `3` Feinte (ou ← →) |
| Confirmer | bouton Confirmer | `Entrée` ou `Espace` |
| Rejouer | bouton Rejouer | `Entrée`, `Espace` ou `R` |
| Cacher / afficher le QR code | | `T` |

Pour désactiver complètement le téléphone : sélectionne l'objet **Le Duel** dans la scène et décoche **Phone Enabled** dans le composant *Duel Game*.

## Jouer avec le téléphone

1. Lance le jeu (Play). Un panneau en haut à droite affiche un **QR code** et une adresse (ex. `192.168.1.23:8080`).
2. Le téléphone doit être sur le **même Wi-Fi** que l'ordinateur.
3. Scanne le QR code avec l'appareil photo → la page manette s'ouvre dans le navigateur (aucune app à installer).
4. Touche une carte (elle s'allume aussi sur l'écran de l'ordi), puis **Confirmer**. Le résultat s'affiche sur les deux écrans ; **Rejouer** marche sur le téléphone comme sur l'ordi.

**Si le téléphone n'arrive pas à se connecter :**
- Windows demande d'autoriser Unity dans le pare-feu la première fois → clique **Autoriser** (réseaux privés). Si tu as refusé : *Pare-feu Windows → Autoriser une application* → coche Unity.
- Les Wi-Fi d'école/publics bloquent souvent les appareils entre eux. Solution : active le **partage de connexion (point d'accès)** du téléphone et connecte l'ordi dessus, puis rescanne.
- Si l'adresse affichée ne correspond pas à ton Wi-Fi (ex. `192.168.56.x` ou `172.x` alors que ton réseau est en `192.168.1.x`), c'est souvent une carte réseau virtuelle (VirtualBox, Hyper-V, VPN) : désactive-la puis relance Play.

## Sons

Les sons sont dans `Assets/LeDuel/Resources/Sounds` (convertis en `.ogg`, silences coupés) :

| Moment | Fichier |
|---|---|
| Ambiance (en boucle) | `ambiance.ogg` — Dark Souls 3, Main Menu Theme |
| Téléphone qui scanne / se reconnecte | `connexion_telephone.ogg` — Dramatic tension drums |
| Sélection d'une carte | `selection.ogg` — UI sound effect |
| Avant la révélation | `tambour_revelation.ogg` — Drum roll (la carte de l'ordi tombe sur le coup final) |
| Victoire | `victoire.ogg` — Final Fantasy, Victory Fanfare |
| Défaite | `defaite.ogg` — Game Fail Fanfare |

L'ambiance baisse pendant le tambour et les fanfares, puis remonte. Les volumes se règlent dans l'Inspector (objet **Le Duel → Duel Game → Sons**). Pour changer un son, remplace le fichier en gardant le même nom.

## Règles

- **La Parade bat l'Attaque** (elle la bloque)
- **La Feinte bat la Parade** (elle la déjoue)
- **L'Attaque bat la Feinte** (elle la prend de vitesse)

L'ordinateur choisit **au hasard** (`Random.Range`) au moment où tu confirmes.

## Où sont les choses

```
Assets/LeDuel/Scripts/DuelGame.cs       ← le jeu : interface, logique, clavier/souris, téléphone
Assets/LeDuel/Scripts/DuelRules.cs      ← les règles (qui bat qui) et les phrases d'explication
Assets/LeDuel/Scripts/DuelClickable.cs  ← boutons/cartes cliquables (survol + clic)
Assets/LeDuel/Resources/Sprites/        ← tes images de l'UI (Unity)
Assets/StreamingAssets/Controller/      ← la page manette envoyée au téléphone (HTML/CSS/JS + tes images)
Packages/com.splatterfacegames.phone-mass-controllers/  ← le package du prof (connexion téléphone)
```

L'interface est construite par code à partir de tes images, aux mêmes positions que tes maquettes 1920×1080. Pour changer une image, remplace le PNG du même nom dans `Resources/Sprites` (et dans `StreamingAssets/Controller/img` pour le téléphone).

## Crédits

- Connexion téléphone : [unity-phone-mass-controllers](https://github.com/splatterfacegames/unity-phone-mass-controllers) par splatterfacegames (licence MIT, incluse dans le package). Le jeu sert lui-même la page manette et la connexion se fait en WebSocket sur le réseau local.
- Police : Lato (SIL Open Font License, voir `Assets/LeDuel/Resources/Fonts/OFL.txt`).
- Design de l'interface : Jay Ferdi.
