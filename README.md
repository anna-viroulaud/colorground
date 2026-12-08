# Colorground

**Colorground** est un petit jeu développé avec **Unity 6000.5.10f1**.

Le joueur évolue sur une arène composée de dalles de quatre couleurs. À chaque manche, une couleur est annoncée pendant un compte à rebours : le joueur doit rejoindre une dalle de cette couleur avant la fin du temps. Toutes les autres dalles tombent, puis l'arène est reconstruite avec des trous.

Le temps disponible diminue progressivement jusqu'à atteindre une limite minimale. Le défi est terminé après dix manches réussies ou lorsque le joueur tombe hors de l'arène.

## Réalisations

- Arène dynamique de 5 × 5 dalles générées dans le script de la partie.
- Quatre couleurs disponibles : rouge, bleu, vert et jaune.
- Manche avec couleur cible affichée à l'écran et compte à rebours.
- Chute automatique des dalles qui ne correspondent pas à la couleur cible.
- Difficulté progressive grâce à un temps de manche de plus en plus court.
- Reconstitution de l'arène avec des trous entre les manches.
- Victoire après dix manches et message de défaite en cas de chute.
- Déplacement du personnage, saut, animation simple des bras et effets sonores.
- Redémarrage rapide de la partie avec la touche **R**.

## Commandes

| Action | Touche |
| --- | --- |
| Se déplacer | **Z, Q, S, D** |
| Sauter | **Espace** |
| Rejouer | **R** |

## Lancer le projet

1. Ouvrir le projet avec Unity **6000.5.10f1**.
2. Ouvrir la scène `Assets/Scenes/SampleScene.unity`.
3. Lancer la scène depuis le bouton Play.

## Structure principale

- `Assets/Scripts/GestionPartie.cs` : création de l'arène, manches, couleurs, chronomètre et fin de partie.
- `Assets/Scripts/Joueur.cs` : déplacements, saut, orientation, animations et sons.
- `Assets/Scripts/Dalle.cs` : changement de couleur et chute des dalles.
- `Assets/Scenes/SampleScene.unity` : scène principale du jeu.
