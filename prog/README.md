# Programmation

*Le Duel* est ma démo de faisabilité : un prototype jouable fait dans **Unity** où **le téléphone du joueur sert de manette**.

C'est un roche-papier-ciseaux version escrime : **la Parade bat l'Attaque**, **la Feinte bat la Parade** et **l'Attaque bat la Feinte**. Le joueur choisit son action sur son téléphone, l'ordinateur choisit au hasard, puis l'écran affiche **VICTOIRE**, **DÉFAITE** ou **ÉGALITÉ**.

Le jeu héberge lui-même la page manette grâce au package *Phone Mass Controllers*. Le joueur scanne un QR code, la manette s'ouvre dans son navigateur sans app à installer, et le téléphone communique avec le jeu en temps réel par le Wi-Fi.

<video width="100%" controls preload="metadata" src="prog/demo-le-duel.mp4" title="Démo de programmation — Le Duel">
  Ton navigateur ne peut pas lire cette vidéo.
</video>

**Crédits :** connexion téléphone par *unity-phone-mass-controllers* (splatterfacegames, MIT)