# Objectif

Dans cette ligue, déplacez l'un de vos agents vers les coordonnées (6,1), et l'autre vers (6,3).

# Règles

Le jeu se joue sur une grille.

Chaque joueur contrôle une équipe d'agents.

## Objectif 1 : l'action MOVE

Chacun de vos agents occupe une case sur la grille. Deux agents ne peuvent pas occuper la même case. Chaque agent possède un agentId unique.

Chaque agent peut effectuer une action MOVE par tour. En affichant une action MOVE x y sur la sortie standard, vous pouvez indiquer à un agent de se déplacer d'une case vers les coordonnées indiquées.

Pour attribuer une action à un agent, affichez sur la sortie standard son agentId suivi de l'action désirée, les deux séparés par un point-virgule.

Par exemple, la ligne suivante :
```
1; MOVE 12 3
```
attribuera l'action MOVE 12 3 à l'agent ayant agentId = 1.

Vous devez envoyer exactement 1 ligne par agent de votre équipe.

Les données de la grille et des agents sont fournies à votre programme via l'entrée standard. Plus de détails dans la section Protocole de jeu.

## Objectif 2 : l'action SHOOT

Vos agents peuvent se déplacer ! Dans cette nouvelle ligue, des agents ennemis sont entrés sur le terrain !

Heureusement, vos agents peuvent aussi effectuer l'action SHOOT.

Dans ce jeu, les agents peuvent se tirer dessus avec des pistolets à eau. Tirer sur un agent augmentera son wetness. Si le wetness (trempage) d'un agent atteint 100 ou plus, il est retiré de la partie.

La quantité de wetness ajoutée à un agent lorsqu'il se fait tirer dessus est égale au soakingPower du tireur. Ceci peut aussi être appelé les dégâts.

Cependant, cette quantité sera divisée par deux si la distance de Manhattan entre les deux agents est supérieure à l'optimalRange du tireur. Le tir échouera si la distance est supérieure à deux fois l'optimalRange, auquel cas aucun dégât n'est infligé.

Les agents ennemis seront présents dans la liste des agents dans l'entrée standard. Vous pouvez les identifier grâce à la variable player. Vous avez également accès a leur agentId et leur wetness. Les agents dont la variable player vaut myId sont les vôtres.

L'action SHOOT id indique à un agent de tirer sur l'agent ayant l'id indiqué. Chaque agent peut effectuer une action SHOOT par tour.

## Conditions de victoire

Dans cette ligue, vous avez deux agents sur une petite grille. Votre objectif est de tirer chaque tour sur l'agent ennemi ayant le plus de trempage avec chacun de vos agents.

## Conditions de défaite

- Un ou plusieurs de vos agents ne tire pas sur l'adversaire le plus trempé.
- Votre programme ne fournit pas de commande dans le temps imparti ou l'une des commandes est invalide.

## 🐞 Conseils de débogage

- Survolez la grille pour voir des informations supplémentaires sur la case sous votre souris.
- Attribuez l'action spéciale MESSAGE text à un agent et ce texte apparaîtra au-dessus de votre agent.
- Appuyez sur l'icône d'engrenage du visualiseur pour accéder à des options d'affichage supplémentaires.
- Utilisez le clavier pour contrôler l'action : barre d'espace pour lire/mettre en pause, flèches pour avancer d'une image à la fois.

# Protocole de jeu

## Entrée d'initialisation

- **Première ligne** : un entier `myId`, identifiant de votre joueur.
- **Deuxième ligne** : un entier `agentDataCount` correspondant au nombre d'agents sur la grille.
- **Les agentDataCount lignes suivantes** : Les 6 informations suivantes pour chaque agent :
  - `agentId` : identifiant unique de cet agent
  - `player` : identifiant du joueur possédant cet agent
  - `shootCooldown` : nombre minimal de tours entre deux tirs pour cet agent
  - `optimalRange` : portée de tir optimale de cet agent
  - `soakingPower` : dégâts de trempage maximaux que peut infliger cet agent
  - `splashBombs` : nombre initial de bombes à eau disponibles pour cet agent
- **Ligne suivante** : deux entiers `width` et `height` pour la taille de la grille.
- **Les width * height lignes suivantes** : Les 3 informations suivantes pour chaque case de la grille :
  - `x` : coordonnée X (0 est tout à gauche)
  - `y` : coordonnée Y (0 est tout en haut)
  - `tile_type` :
    - 0 pour une case vide
    - 1 pour une couverture basse
    - 2 pour une couverture haute

## Entrée pour un tour de jeu

- **Première ligne** : un entier `agentCount` correspondant au nombre d'agents restants sur la grille.
- **Les agentCount lignes suivantes** : Les 6 informations suivantes pour chaque agent :
  - `agentId` : identifiant unique de cet agent
  - `x` : coordonnée X (0 est tout à gauche)
  - `y` : coordonnée Y (0 est tout en haut)
  - `cooldown` : nombre de tours restant avant que cet agent puisse à nouveau tirer
  - `splashBombs` : quantité actuelle de bombes à eau disponibles pour cet agent
  - `wetness` : trempage actuel de l'agent
- **Ligne suivante** : un entier `myAgentCount` correspondant au nombre d'agents contrôlés par le joueur.

## Sortie

Une seule ligne par agent, précédée de son agentId et suivie de ses actions :

### Au maximum une action de déplacement :
- `MOVE x y` : Tente de se déplacer vers la position x, y.

### Au maximum une action de combat :
- `SHOOT id` : Tente de tirer sur l'agent agentId.
- `THROW` : Tente de lancer une bombe à eau à la position x, y.
- `HUNKER_DOWN` : Se recroqueviller pour bénéficier de 25% de réduction de dégâts contre les attaques ennemies ce tour.

### Au maximum une action de message :
- `MESSAGE text` : Affiche text dans le visualiseur. Utile pour le débogage.

Les instructions sont séparées par des points-virgules. Par exemple, la ligne suivante :
```
3;MOVE 12 3;SHOOT 5
```
Cela indique à l'agent 3 de se déplacer vers les coordonnées (12, 3) puis de tirer sur l'agent 5.

**Remarque** : Le agentId au début peut être omis. Dans ce cas, les actions sont attribuées aux agents dans l'ordre croissant de leur agentId.

## Contraintes

- Temps de réponse par tour ≤ 50 ms
- Temps de réponse pour le premier tour ≤ 1000 ms
